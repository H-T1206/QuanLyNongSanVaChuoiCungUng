using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    public class LoNongSanRepository(IDbConnectionFactory db) : ILoNongSanRepository
    {
        private const string Cot = @"
            lo.Id, lo.Ma, lo.TrangTraiId, tt.Ten AS TenTrangTrai, tt.ChuTrangTraiId,
            tk.HoTen AS TenChuTrangTrai,
            lo.SanPhamId, sp.Ten AS TenSanPham, sp.DonViTinh,
            lo.NgayThuHoach, lo.SoLuong, lo.HanSuDung, lo.TrangThai, lo.GhiChu,
            lo.NgayTao, lo.NguoiTao, lo.NguoiCapNhat";

        // Không lọc sp.DaXoa: sản phẩm đã xoá mềm thì lô cũ vẫn phải hiện được tên
        private const string TuBang = @"
            FROM LoNongSan lo
            JOIN TrangTrai tt ON tt.Id = lo.TrangTraiId
            JOIN TaiKhoan tk ON tk.Id = tt.ChuTrangTraiId
            JOIN SanPham sp ON sp.Id = lo.SanPhamId
            WHERE lo.DaXoa = 0";

        // ---------- Xem ----------

        public async Task<(IEnumerable<LoNongSan> DanhSach, int TongSoBanGhi)> TimKiemAsync(TimKiemLoNongSanRequest dk, int? nongDanId)
        {
            using var conn = db.CreateConnection();

            const string dieuKien = TuBang + @"
              AND (@NongDanId IS NULL OR tt.ChuTrangTraiId = @NongDanId)
              AND (@TuKhoa IS NULL OR lo.Ma LIKE @TuKhoa OR sp.Ten LIKE @TuKhoa OR tt.Ten LIKE @TuKhoa)
              AND (@TrangThai IS NULL OR lo.TrangThai = @TrangThai)
              AND (@SanPhamId IS NULL OR lo.SanPhamId = @SanPhamId)
              AND (@TrangTraiId IS NULL OR lo.TrangTraiId = @TrangTraiId)
              AND (@TuNgay IS NULL OR lo.NgayThuHoach >= @TuNgay)
              AND (@DenNgay IS NULL OR lo.NgayThuHoach <= @DenNgay)";

            const string sql = @"
                SELECT COUNT(*) " + dieuKien + @";

                SELECT " + Cot + dieuKien + @"
                ORDER BY
                    CASE WHEN @SapXep = 'han_su_dung' THEN lo.HanSuDung END,
                    CASE WHEN @SapXep = 'thu_hoach' THEN lo.NgayThuHoach END DESC,
                    CASE WHEN @SapXep = 'so_luong_giam' THEN lo.SoLuong END DESC,
                    lo.Id DESC
                OFFSET @BoQua ROWS FETCH NEXT @SoDong ROWS ONLY;";

            var thamSo = new
            {
                NongDanId = nongDanId,
                TuKhoa = string.IsNullOrWhiteSpace(dk.TuKhoa) ? null : $"%{dk.TuKhoa.Trim()}%",
                TrangThai = string.IsNullOrWhiteSpace(dk.TrangThai) ? null : dk.TrangThai.Trim(),
                dk.SanPhamId,
                dk.TrangTraiId,
                TuNgay = dk.TuNgay?.ToDateTime(TimeOnly.MinValue),
                DenNgay = dk.DenNgay?.ToDateTime(TimeOnly.MinValue),
                dk.SapXep,
                BoQua = (long)(dk.Trang - 1) * dk.SoDong,
                dk.SoDong
            };

            using var ketQua = await conn.QueryMultipleAsync(sql, thamSo);
            var tong = await ketQua.ReadSingleAsync<int>();
            var danhSach = await ketQua.ReadAsync<LoNongSan>();
            return (danhSach, tong);
        }

        public async Task<LoNongSan?> LayTheoIdAsync(int id)
        {
            using var conn = db.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<LoNongSan>(
                "SELECT " + Cot + TuBang + " AND lo.Id = @Id", new { Id = id });
        }

        public async Task<IEnumerable<SuKienTruyXuat>> LayHanhTrinhAsync(int id)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                SELECT sk.LoaiSuKien, sk.ThoiGian, tk.HoTen AS NguoiThucHien, sk.DiaDiem, sk.MoTa
                FROM SuKienTruyXuat sk
                LEFT JOIN TaiKhoan tk ON tk.Id = sk.NguoiThucHienId
                WHERE sk.LoNongSanId = @Id
                ORDER BY sk.ThoiGian, sk.Id";
            return await conn.QueryAsync<SuKienTruyXuat>(sql, new { Id = id });
        }

        // ---------- Đăng ký ----------

        // Lưu lô và sự kiện đầu tiên trong một transaction: được cả hai hoặc không có gì
        public async Task<int> ThemAsync(LoNongSan lo, string diaDiem)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                SET XACT_ABORT ON;
                BEGIN TRAN;

                INSERT INTO LoNongSan (Ma, TrangTraiId, SanPhamId, NgayThuHoach, SoLuong, HanSuDung, TrangThai, GhiChu, NguoiTao)
                VALUES (LEFT(REPLACE(CAST(NEWID() AS VARCHAR(36)), '-', ''), 20),   -- mã tạm
                        @TrangTraiId, @SanPhamId, @NgayThuHoach, @SoLuong, @HanSuDung, @TrangThai, @GhiChu, @NguoiTao);

                DECLARE @IdMoi INT = CAST(SCOPE_IDENTITY() AS INT);

                -- LOT-2026-00001: năm đăng ký + số thứ tự 5 chữ số
                UPDATE LoNongSan
                SET Ma = 'LOT-' + FORMAT(DATEADD(HOUR, 7, SYSUTCDATETIME()), 'yyyy') + '-' + FORMAT(@IdMoi, 'D5')
                WHERE Id = @IdMoi;

                INSERT INTO SuKienTruyXuat (LoNongSanId, LoaiSuKien, NguoiThucHienId, DiaDiem, MoTa, BangGoc, IdBanGhiGoc)
                VALUES (@IdMoi, 'DANG_KY', @NguoiTao, @DiaDiem, @MoTa, 'LoNongSan', @IdMoi);

                COMMIT;
                SELECT @IdMoi;";
            return await conn.ExecuteScalarAsync<int>(sql, new
            {
                lo.TrangTraiId,
                lo.SanPhamId,
                lo.NgayThuHoach,
                lo.SoLuong,
                lo.HanSuDung,
                lo.TrangThai,
                lo.GhiChu,
                lo.NguoiTao,
                DiaDiem = diaDiem,
                MoTa = TaoMoTa(lo)
            });
        }

        // ---------- Sửa ----------

        // Trả về false nếu lô vừa được kiểm định xong, không còn sửa được nữa
        public async Task<bool> CapNhatAsync(LoNongSan lo, string diaDiem)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                SET XACT_ABORT ON;
                BEGIN TRAN;

                UPDATE LoNongSan
                SET TrangTraiId = @TrangTraiId, SanPhamId = @SanPhamId, NgayThuHoach = @NgayThuHoach,
                    SoLuong = @SoLuong, HanSuDung = @HanSuDung, GhiChu = @GhiChu,
                    NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiCapNhat
                WHERE Id = @Id AND DaXoa = 0 AND TrangThai = 'DA_DANG_KY';

                DECLARE @SoDongSua INT = @@ROWCOUNT;

                -- Sửa luôn sự kiện đăng ký để hành trình khớp với lô
                IF @SoDongSua = 1
                    UPDATE SuKienTruyXuat
                    SET DiaDiem = @DiaDiem, MoTa = @MoTa
                    WHERE LoNongSanId = @Id AND LoaiSuKien = 'DANG_KY';

                COMMIT;
                SELECT @SoDongSua;";
            var soDong = await conn.ExecuteScalarAsync<int>(sql, new
            {
                lo.Id,
                lo.TrangTraiId,
                lo.SanPhamId,
                lo.NgayThuHoach,
                lo.SoLuong,
                lo.HanSuDung,
                lo.GhiChu,
                lo.NguoiCapNhat,
                DiaDiem = diaDiem,
                MoTa = TaoMoTa(lo)
            });
            return soDong == 1;
        }

        private static string TaoMoTa(LoNongSan lo) => $"Thu hoạch ngày {lo.NgayThuHoach:dd/MM/yyyy}";
    }
}