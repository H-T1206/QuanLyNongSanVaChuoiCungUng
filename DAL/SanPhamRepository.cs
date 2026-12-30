using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    public class SanPhamRepository(IDbConnectionFactory db) : ISanPhamRepository
    {
        private const string Cot = @"
            Id, Ma, Ten, NhomSanPham, DonViTinh, SoNgayBaoQuan, NgayTao, NguoiTao, NgayCapNhat, NguoiCapNhat";

        public async Task<(IEnumerable<SanPham> DanhSach, int TongSoBanGhi)> TimKiemAsync(TimKiemSanPhamRequest dk)
        {
            using var conn = db.CreateConnection();

            const string tuVaDieuKien = @"
                FROM SanPham
                WHERE DaXoa = 0
                  AND (@TuKhoa IS NULL OR Ma LIKE @TuKhoa OR Ten LIKE @TuKhoa)
                  AND (@Nhom IS NULL OR NhomSanPham = @Nhom)";

            const string sql = @"
                SELECT COUNT(*) " + tuVaDieuKien + @";
                SELECT " + Cot + tuVaDieuKien + @"
                ORDER BY
                    CASE WHEN @SapXep = 'ten' THEN Ten END,
                    CASE WHEN @SapXep = 'ten_giam' THEN Ten END DESC,
                    CASE WHEN @SapXep = 'bao_quan' THEN SoNgayBaoQuan END,
                    CASE WHEN @SapXep = 'bao_quan_giam' THEN SoNgayBaoQuan END DESC,
                Id DESC
                OFFSET @BoQua ROWS FETCH NEXT @SoDong ROWS ONLY;";

            var thamSo = new
            {
                TuKhoa = string.IsNullOrWhiteSpace(dk.TuKhoa) ? null : $"%{dk.TuKhoa.Trim()}%",
                Nhom = string.IsNullOrWhiteSpace(dk.Nhom) ? null : dk.Nhom.Trim(),
                dk.SapXep,
                BoQua = (long)(dk.Trang - 1) * dk.SoDong,
                dk.SoDong
            };

            using var ketQua = await conn.QueryMultipleAsync(sql, thamSo);
            var tong = await ketQua.ReadSingleAsync<int>();
            var danhSach = await ketQua.ReadAsync<SanPham>();
            return (danhSach, tong);
        }

        public async Task<IEnumerable<SanPham>> LayTatCaAsync()
        {
            using var conn = db.CreateConnection();
            return await conn.QueryAsync<SanPham>(
                "SELECT " + Cot + " FROM SanPham WHERE DaXoa = 0 ORDER BY Ten");
        }

        public async Task<SanPham?> LayTheoIdAsync(int id)
        {
            using var conn = db.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<SanPham>(
                "SELECT " + Cot + " FROM SanPham WHERE Id = @Id AND DaXoa = 0", new { Id = id });
        }

        public async Task<bool> TenDaTonTaiAsync(string ten, int? boQuaId)
        {
            using var conn = db.CreateConnection();
            // boQuaId: khi sửa, bỏ qua chính sản phẩm đang sửa
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM SanPham
                    WHERE Ten = @Ten AND DaXoa = 0 AND (@BoQuaId IS NULL OR Id <> @BoQuaId)
                ) THEN 1 ELSE 0 END";
            return await conn.ExecuteScalarAsync<bool>(sql, new { Ten = ten, BoQuaId = boQuaId });
        }

        public async Task<int> ThemAsync(SanPham sp)
        {
            using var conn = db.CreateConnection();
            // Mã lấy theo Id tự tăng → không bao giờ trùng, kể cả khi 2 người thêm cùng lúc
            // Đặt tên @IdMoi (không dùng @Id) vì Dapper đã tạo tham số @Id từ thuộc tính sp.Id
            const string sql = @"
                SET XACT_ABORT ON;
                BEGIN TRAN;
                    INSERT INTO SanPham (Ma, Ten, NhomSanPham, DonViTinh, SoNgayBaoQuan, NguoiTao)
                    VALUES (LEFT(REPLACE(CAST(NEWID() AS VARCHAR(36)), '-', ''), 20),   -- mã tạm
                            @Ten, @NhomSanPham, @DonViTinh, @SoNgayBaoQuan, @NguoiTao);

                    DECLARE @IdMoi INT = CAST(SCOPE_IDENTITY() AS INT);
                    UPDATE SanPham SET Ma = 'SP-' + FORMAT(@IdMoi, 'D4') WHERE Id = @IdMoi;   -- SP-0001
                COMMIT;
                SELECT @IdMoi;";
            return await conn.ExecuteScalarAsync<int>(sql, sp);
        }

        public async Task CapNhatAsync(SanPham sp)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                UPDATE SanPham
                SET Ten = @Ten, NhomSanPham = @NhomSanPham, DonViTinh = @DonViTinh,
                    SoNgayBaoQuan = @SoNgayBaoQuan,
                    NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiCapNhat
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, sp);
        }

        public async Task XoaMemAsync(int id, int nguoiXoa)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                UPDATE SanPham
                SET DaXoa = 1, NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiXoa
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, new { Id = id, NguoiXoa = nguoiXoa });
        }
    }
}