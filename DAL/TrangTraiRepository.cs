using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    public class TrangTraiRepository(IDbConnectionFactory db) : ITrangTraiRepository
    {
        private const string CotTrangTrai = @"
            tt.Id, tt.Ma, tt.Ten, tt.ChuTrangTraiId,
            tk.HoTen AS TenChuTrangTrai, tk.Email AS EmailChuTrangTrai,
            tt.DiaChi, tt.Tinh, tt.DienTichHa,
            tt.NgayTao, tt.NguoiTao, tt.NgayCapNhat, tt.NguoiCapNhat";

        private const string TuBang = @"
            FROM TrangTrai tt
            JOIN TaiKhoan tk ON tk.Id = tt.ChuTrangTraiId
            WHERE tt.DaXoa = 0";

        public async Task<(IEnumerable<TrangTrai> DanhSach, int TongSoBanGhi)> TimKiemAsync(TimKiemTrangTraiRequest dk)
        {
            using var conn = db.CreateConnection();

            const string dieuKien = TuBang + @"
              AND (@TuKhoa IS NULL OR tt.Ma LIKE @TuKhoa OR tt.Ten LIKE @TuKhoa OR tk.HoTen LIKE @TuKhoa)
              AND (@Tinh IS NULL OR tt.Tinh = @Tinh)
              AND (@ChuTrangTraiId IS NULL OR tt.ChuTrangTraiId = @ChuTrangTraiId)";

            const string sql = @"
                SELECT COUNT(*) " + dieuKien + @";

                SELECT " + CotTrangTrai + dieuKien + @"
                ORDER BY
                    CASE WHEN @SapXep = 'ten' THEN tt.Ten END,
                    CASE WHEN @SapXep = 'ten_giam' THEN tt.Ten END DESC,
                    CASE WHEN @SapXep = 'dien_tich' THEN tt.DienTichHa END,
                    CASE WHEN @SapXep = 'dien_tich_giam' THEN tt.DienTichHa END DESC,
                    tt.Id DESC
                OFFSET @BoQua ROWS FETCH NEXT @SoDong ROWS ONLY;";

            var thamSo = new
            {
                TuKhoa = string.IsNullOrWhiteSpace(dk.TuKhoa) ? null : $"%{dk.TuKhoa.Trim()}%",
                Tinh = string.IsNullOrWhiteSpace(dk.Tinh) ? null : dk.Tinh.Trim(),
                dk.ChuTrangTraiId,
                dk.SapXep,
                BoQua = (long)(dk.Trang - 1) * dk.SoDong,
                dk.SoDong
            };

            using var ketQua = await conn.QueryMultipleAsync(sql, thamSo);
            var tong = await ketQua.ReadSingleAsync<int>();
            var danhSach = await ketQua.ReadAsync<TrangTrai>();
            return (danhSach, tong);
        }

        public async Task<TrangTrai?> LayTheoIdAsync(int id)
        {
            using var conn = db.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<TrangTrai>(
                "SELECT " + CotTrangTrai + TuBang + " AND tt.Id = @Id", new { Id = id });
        }

        // Cùng một chủ không được có 2 trang trại trùng tên; 2 nông dân khác nhau thì được
        public async Task<bool> TenDaTonTaiAsync(string ten, int chuTrangTraiId, int? boQuaId)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM TrangTrai
                    WHERE DaXoa = 0 AND Ten = @Ten AND ChuTrangTraiId = @ChuTrangTraiId
                      AND (@BoQuaId IS NULL OR Id <> @BoQuaId)
                ) THEN 1 ELSE 0 END";
            return await conn.ExecuteScalarAsync<bool>(sql,
                new { Ten = ten, ChuTrangTraiId = chuTrangTraiId, BoQuaId = boQuaId });
        }

        // Trang trại đã có lô thì không cho xoá (lô cần trang trại để truy xuất nguồn gốc)
        public async Task<bool> CoLoNongSanAsync(int id)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM LoNongSan WHERE TrangTraiId = @Id AND DaXoa = 0
                ) THEN 1 ELSE 0 END";
            return await conn.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<int> ThemAsync(TrangTrai tt)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                SET XACT_ABORT ON;
                BEGIN TRAN;
                INSERT INTO TrangTrai (Ma, Ten, ChuTrangTraiId, DiaChi, Tinh, DienTichHa, NguoiTao)
                VALUES (LEFT(REPLACE(CAST(NEWID() AS VARCHAR(36)), '-', ''), 20),
                        @Ten, @ChuTrangTraiId, @DiaChi, @Tinh, @DienTichHa, @NguoiTao);
                DECLARE @IdMoi INT = CAST(SCOPE_IDENTITY() AS INT);
                UPDATE TrangTrai SET Ma = 'TT-' + FORMAT(@IdMoi, 'D4') WHERE Id = @IdMoi;
                COMMIT;
                SELECT @IdMoi;";
            return await conn.ExecuteScalarAsync<int>(sql, new
            {
                tt.Ten,
                tt.ChuTrangTraiId,
                tt.DiaChi,
                tt.Tinh,
                tt.DienTichHa,
                tt.NguoiTao
            });
        }

        public async Task CapNhatAsync(TrangTrai tt)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                UPDATE TrangTrai
                SET Ten = @Ten, ChuTrangTraiId = @ChuTrangTraiId, DiaChi = @DiaChi,
                    Tinh = @Tinh, DienTichHa = @DienTichHa,
                    NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiCapNhat
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, new
            {
                tt.Id,
                tt.Ten,
                tt.ChuTrangTraiId,
                tt.DiaChi,
                tt.Tinh,
                tt.DienTichHa,
                tt.NguoiCapNhat
            });
        }

        public async Task XoaMemAsync(int id, int nguoiXoa)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                UPDATE TrangTrai
                SET DaXoa = 1, NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiXoa
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, new { Id = id, NguoiXoa = nguoiXoa });
        }
    }
}