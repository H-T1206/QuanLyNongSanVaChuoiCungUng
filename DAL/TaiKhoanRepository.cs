using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    public class TaiKhoanRepository(IDbConnectionFactory db) : ITaiKhoanRepository
    {
        private const string SqlChonTaiKhoan = @"
            SELECT tk.Id, tk.Email, tk.MatKhauBam, tk.HoTen, tk.SoDienThoai, tk.VaiTroId,
                   vt.Ma AS MaVaiTro, tk.BiKhoa, tk.LanDangNhapCuoi, tk.NgayTao
            FROM TaiKhoan tk
            JOIN VaiTro vt ON vt.Id = tk.VaiTroId
            WHERE tk.DaXoa = 0";

        public async Task<TaiKhoan?> LayTheoEmailAsync(string email)
        {
            using var conn = db.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<TaiKhoan>(
                SqlChonTaiKhoan + " AND tk.Email = @Email", new { Email = email });
        }

        public async Task<TaiKhoan?> LayTheoIdAsync(int id)
        {
            using var conn = db.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<TaiKhoan>(
                SqlChonTaiKhoan + " AND tk.Id = @Id", new { Id = id });
        }

        public async Task<bool> EmailDaTonTaiAsync(string email)
        {
            using var conn = db.CreateConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM TaiKhoan WHERE Email = @Email) THEN 1 ELSE 0 END";
            return await conn.ExecuteScalarAsync<bool>(sql, new { Email = email });
        }

        public async Task<bool> CoTaiKhoanVaiTroAsync(byte vaiTroId)
        {
            using var conn = db.CreateConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM TaiKhoan WHERE VaiTroId = @VaiTroId AND DaXoa = 0) THEN 1 ELSE 0 END";
            return await conn.ExecuteScalarAsync<bool>(sql, new { VaiTroId = vaiTroId });
        }

        public async Task<int> ThemAsync(TaiKhoan taiKhoan)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                INSERT INTO TaiKhoan (Email, MatKhauBam, HoTen, SoDienThoai, VaiTroId)
                OUTPUT INSERTED.Id
                VALUES (@Email, @MatKhauBam, @HoTen, @SoDienThoai, @VaiTroId);";
            return await conn.ExecuteScalarAsync<int>(sql, taiKhoan);
        }

        public async Task CapNhatLanDangNhapAsync(int id, DateTime thoiGian)
        {
            using var conn = db.CreateConnection();
            await conn.ExecuteAsync("UPDATE TaiKhoan SET LanDangNhapCuoi = @ThoiGian WHERE Id = @Id",
                new { Id = id, ThoiGian = thoiGian });
        }
        public async Task CapNhatMatKhauAsync(int id, string matKhauBam)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                UPDATE TaiKhoan
                SET MatKhauBam = @MatKhauBam, NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @Id
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, new { Id = id, MatKhauBam = matKhauBam });
        }
    }
}