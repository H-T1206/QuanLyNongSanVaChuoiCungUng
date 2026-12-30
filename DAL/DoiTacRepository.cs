using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    // loai.Bang và loai.TienToMa là hằng số trong code, không phải dữ liệu người dùng gửi lên
    // nên ghép vào câu SQL được. Dữ liệu người dùng vẫn truyền bằng tham số @...
    public class DoiTacRepository(IDbConnectionFactory db) : IDoiTacRepository
    {
        private const string Cot = @"
            dt.Id, dt.Ma, dt.Ten, dt.TaiKhoanQuanLyId,
            tk.HoTen AS TenTaiKhoan, tk.Email AS EmailTaiKhoan,
            dt.DiaChi, dt.SoDienThoai, dt.NguoiLienHe,
            dt.NgayTao, dt.NguoiTao, dt.NgayCapNhat, dt.NguoiCapNhat";

        // LEFT JOIN vì đối tác có thể chưa gán tài khoản
        private static string TuBang(LoaiDoiTac loai) => $@"
            FROM {loai.Bang} dt
            LEFT JOIN TaiKhoan tk ON tk.Id = dt.TaiKhoanQuanLyId
            WHERE dt.DaXoa = 0";

        public async Task<(IEnumerable<DoiTac> DanhSach, int TongSoBanGhi)> TimKiemAsync(LoaiDoiTac loai, TimKiemDoiTacRequest dk)
        {
            using var conn = db.CreateConnection();

            var dieuKien = TuBang(loai) + @"
              AND (@TuKhoa IS NULL OR dt.Ma LIKE @TuKhoa OR dt.Ten LIKE @TuKhoa OR dt.SoDienThoai LIKE @TuKhoa)
              AND (@CoTaiKhoan IS NULL
                   OR (@CoTaiKhoan = 1 AND dt.TaiKhoanQuanLyId IS NOT NULL)
                   OR (@CoTaiKhoan = 0 AND dt.TaiKhoanQuanLyId IS NULL))";

            var sql = "SELECT COUNT(*) " + dieuKien + @";

                SELECT " + Cot + dieuKien + @"
                ORDER BY
                    CASE WHEN @SapXep = 'ten' THEN dt.Ten END,
                    CASE WHEN @SapXep = 'ten_giam' THEN dt.Ten END DESC,
                    dt.Id DESC
                OFFSET @BoQua ROWS FETCH NEXT @SoDong ROWS ONLY;";

            var thamSo = new
            {
                TuKhoa = string.IsNullOrWhiteSpace(dk.TuKhoa) ? null : $"%{dk.TuKhoa.Trim()}%",
                dk.CoTaiKhoan,
                dk.SapXep,
                BoQua = (long)(dk.Trang - 1) * dk.SoDong,
                dk.SoDong
            };

            using var ketQua = await conn.QueryMultipleAsync(sql, thamSo);
            var tong = await ketQua.ReadSingleAsync<int>();
            var danhSach = await ketQua.ReadAsync<DoiTac>();
            return (danhSach, tong);
        }

        public async Task<DoiTac?> LayTheoIdAsync(LoaiDoiTac loai, int id)
        {
            using var conn = db.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<DoiTac>(
                "SELECT " + Cot + TuBang(loai) + " AND dt.Id = @Id", new { Id = id });
        }

        public async Task<bool> TenDaTonTaiAsync(LoaiDoiTac loai, string ten, int? boQuaId)
        {
            using var conn = db.CreateConnection();
            var sql = $@"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM {loai.Bang}
                    WHERE DaXoa = 0 AND Ten = @Ten AND (@BoQuaId IS NULL OR Id <> @BoQuaId)
                ) THEN 1 ELSE 0 END";
            return await conn.ExecuteScalarAsync<bool>(sql, new { Ten = ten, BoQuaId = boQuaId });
        }

        // Mỗi tài khoản chỉ quản lý một đối tác
        public async Task<bool> TaiKhoanDaDuocGanAsync(LoaiDoiTac loai, int taiKhoanId, int? boQuaId)
        {
            using var conn = db.CreateConnection();
            var sql = $@"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM {loai.Bang}
                    WHERE TaiKhoanQuanLyId = @TaiKhoanId AND (@BoQuaId IS NULL OR Id <> @BoQuaId)
                ) THEN 1 ELSE 0 END";
            return await conn.ExecuteScalarAsync<bool>(sql, new { TaiKhoanId = taiKhoanId, BoQuaId = boQuaId });
        }

        // Đại lý đã có kho, siêu thị đã có chuyến hàng thì không cho xoá
        public async Task<bool> DangDuocDungAsync(LoaiDoiTac loai, int id)
        {
            using var conn = db.CreateConnection();
            var bangCon = loai == LoaiDoiTac.DaiLy
                ? "KhoTrungGian WHERE DaiLyId = @Id"
                : "ChuyenHang WHERE SieuThiId = @Id";
            var sql = $"SELECT CASE WHEN EXISTS (SELECT 1 FROM {bangCon} AND DaXoa = 0) THEN 1 ELSE 0 END";
            return await conn.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<int> ThemAsync(LoaiDoiTac loai, DoiTac dt)
        {
            using var conn = db.CreateConnection();
            var sql = $@"
                SET XACT_ABORT ON;
                BEGIN TRAN;
                INSERT INTO {loai.Bang} (Ma, Ten, TaiKhoanQuanLyId, DiaChi, SoDienThoai, NguoiLienHe, NguoiTao)
                VALUES (LEFT(REPLACE(CAST(NEWID() AS VARCHAR(36)), '-', ''), 20),   -- mã tạm
                        @Ten, @TaiKhoanQuanLyId, @DiaChi, @SoDienThoai, @NguoiLienHe, @NguoiTao);
                DECLARE @IdMoi INT = CAST(SCOPE_IDENTITY() AS INT);
                UPDATE {loai.Bang} SET Ma = '{loai.TienToMa}-' + FORMAT(@IdMoi, 'D4') WHERE Id = @IdMoi;
                COMMIT;
                SELECT @IdMoi;";
            return await conn.ExecuteScalarAsync<int>(sql, new
            {
                dt.Ten,
                dt.TaiKhoanQuanLyId,
                dt.DiaChi,
                dt.SoDienThoai,
                dt.NguoiLienHe,
                dt.NguoiTao
            });
        }

        public async Task CapNhatAsync(LoaiDoiTac loai, DoiTac dt)
        {
            using var conn = db.CreateConnection();
            var sql = $@"
                UPDATE {loai.Bang}
                SET Ten = @Ten, TaiKhoanQuanLyId = @TaiKhoanQuanLyId, DiaChi = @DiaChi,
                    SoDienThoai = @SoDienThoai, NguoiLienHe = @NguoiLienHe,
                    NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiCapNhat
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, new
            {
                dt.Id,
                dt.Ten,
                dt.TaiKhoanQuanLyId,
                dt.DiaChi,
                dt.SoDienThoai,
                dt.NguoiLienHe,
                dt.NguoiCapNhat
            });
        }

        // Xoá mềm, đồng thời gỡ tài khoản để tài khoản đó gán được cho đối tác khác
        public async Task XoaMemAsync(LoaiDoiTac loai, int id, int nguoiXoa)
        {
            using var conn = db.CreateConnection();
            var sql = $@"
                UPDATE {loai.Bang}
                SET DaXoa = 1, TaiKhoanQuanLyId = NULL,
                    NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiXoa
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, new { Id = id, NguoiXoa = nguoiXoa });
        }
    }
}