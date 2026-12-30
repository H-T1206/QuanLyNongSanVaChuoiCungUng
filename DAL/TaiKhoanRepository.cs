using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    public class TaiKhoanRepository(IDbConnectionFactory db) : ITaiKhoanRepository
    {
        private const string CotTaiKhoan = @"
            tk.Id, tk.Email, tk.MatKhauBam, tk.HoTen, tk.SoDienThoai, tk.VaiTroId,
            vt.Ma AS MaVaiTro, tk.BiKhoa, tk.LanDangNhapCuoi, tk.NgayTao, tk.NguoiTao";

        private const string SqlChonTaiKhoan = @"
            SELECT " + CotTaiKhoan + @"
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
            // Kiểm tra cả tài khoản đã xoá mềm vì cột Email có ràng buộc UNIQUE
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
                INSERT INTO TaiKhoan (Email, MatKhauBam, HoTen, SoDienThoai, VaiTroId, NguoiTao)
                OUTPUT INSERTED.Id
                VALUES (@Email, @MatKhauBam, @HoTen, @SoDienThoai, @VaiTroId, @NguoiTao);";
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

        public async Task<(IEnumerable<TaiKhoan> DanhSach, int TongSoBanGhi)> TimKiemAsync(TimKiemTaiKhoanRequest dk)
        {
            using var conn = db.CreateConnection();

            // Điều kiện lọc: tham số nào NULL thì bỏ qua điều kiện đó
            const string tuVaDieuKien = @"
                FROM TaiKhoan tk
                JOIN VaiTro vt ON vt.Id = tk.VaiTroId
                WHERE tk.DaXoa = 0
                  AND (@TuKhoa IS NULL OR tk.Email LIKE @TuKhoa OR tk.HoTen LIKE @TuKhoa)
                  AND (@VaiTro IS NULL OR vt.Ma = @VaiTro)
                  AND (@BiKhoa IS NULL OR tk.BiKhoa = @BiKhoa)";

            const string sql = @"
                SELECT COUNT(*) " + tuVaDieuKien + @";

                SELECT " + CotTaiKhoan + tuVaDieuKien + @"
                ORDER BY tk.Id DESC
                OFFSET @BoQua ROWS FETCH NEXT @SoDong ROWS ONLY;";

            var thamSo = new
            {
                TuKhoa = string.IsNullOrWhiteSpace(dk.TuKhoa) ? null : $"%{dk.TuKhoa.Trim()}%",
                VaiTro = string.IsNullOrWhiteSpace(dk.VaiTro) ? null : dk.VaiTro.Trim().ToUpperInvariant(),
                dk.BiKhoa,
                BoQua = (long)(dk.Trang - 1) * dk.SoDong,
                dk.SoDong
            };

            using var ketQua = await conn.QueryMultipleAsync(sql, thamSo);
            var tong = await ketQua.ReadSingleAsync<int>();
            var danhSach = await ketQua.ReadAsync<TaiKhoan>();
            return (danhSach, tong);
        }

        public async Task CapNhatKhoaAsync(int id, bool biKhoa, int nguoiCapNhat)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                UPDATE TaiKhoan
                SET BiKhoa = @BiKhoa, NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiCapNhat
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, new { Id = id, BiKhoa = biKhoa, NguoiCapNhat = nguoiCapNhat });
        }

        public async Task CapNhatVaiTroAsync(int id, byte vaiTroId, int nguoiCapNhat)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                UPDATE TaiKhoan
                SET VaiTroId = @VaiTroId, NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiCapNhat
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, new { Id = id, VaiTroId = vaiTroId, NguoiCapNhat = nguoiCapNhat });
        }

        // Tài khoản đang là chủ trang trại hoặc đang quản lý đại lý, siêu thị
        public async Task<bool> DangDuocGanAsync(int id)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                SELECT CASE WHEN
                       EXISTS (SELECT 1 FROM TrangTrai WHERE ChuTrangTraiId = @Id AND DaXoa = 0)
                    OR EXISTS (SELECT 1 FROM DaiLy WHERE TaiKhoanQuanLyId = @Id AND DaXoa = 0)
                    OR EXISTS (SELECT 1 FROM SieuThi WHERE TaiKhoanQuanLyId = @Id AND DaXoa = 0)
                THEN 1 ELSE 0 END";
            return await conn.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }
    }
}