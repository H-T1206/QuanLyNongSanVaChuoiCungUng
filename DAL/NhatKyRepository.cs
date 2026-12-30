using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    public class NhatKyRepository(IDbConnectionFactory db) : INhatKyRepository
    {
        public async Task GhiAsync(NhatKyHeThong nk)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                INSERT INTO NhatKyHeThong (TaiKhoanId, HanhDong, TenBang, IdBanGhi, GiaTriCu, GiaTriMoi, DiaChiIP)
                VALUES (@TaiKhoanId, @HanhDong, @TenBang, @IdBanGhi, @GiaTriCu, @GiaTriMoi, @DiaChiIP);";
            await conn.ExecuteAsync(sql, nk);
        }

        public async Task<(IEnumerable<NhatKyHeThong> DanhSach, int TongSoBanGhi)> TimKiemAsync(TimKiemNhatKyRequest dk)
        {
            using var conn = db.CreateConnection();

            const string tuVaDieuKien = @"
                FROM NhatKyHeThong nk
                LEFT JOIN TaiKhoan tk ON tk.Id = nk.TaiKhoanId
                WHERE (@TenBang IS NULL OR nk.TenBang = @TenBang)
                  AND (@IdBanGhi IS NULL OR nk.IdBanGhi = @IdBanGhi)
                                    AND (@TaiKhoanId IS NULL OR nk.TaiKhoanId = @TaiKhoanId)
                  AND (@NguoiThaoTac IS NULL OR tk.Email LIKE @NguoiThaoTac)
                  AND (@HanhDong IS NULL OR nk.HanhDong = @HanhDong)
                  AND (@TuNgay IS NULL OR nk.NgayTao >= @TuNgay)
                  AND (@DenNgay IS NULL OR nk.NgayTao < DATEADD(DAY, 1, @DenNgay))";

            const string sql = @"
                SELECT COUNT(*) " + tuVaDieuKien + @";

                SELECT nk.Id, nk.TaiKhoanId, tk.Email AS EmailNguoiThaoTac, nk.HanhDong, nk.TenBang,
                       nk.IdBanGhi, nk.GiaTriCu, nk.GiaTriMoi, nk.DiaChiIP, nk.NgayTao
                " + tuVaDieuKien + @"
                ORDER BY nk.Id DESC
                OFFSET @BoQua ROWS FETCH NEXT @SoDong ROWS ONLY;";

            var thamSo = new
            {
                TenBang = string.IsNullOrWhiteSpace(dk.TenBang) ? null : dk.TenBang.Trim(),
                IdBanGhi = string.IsNullOrWhiteSpace(dk.IdBanGhi) ? null : dk.IdBanGhi.Trim(),
                dk.TaiKhoanId,
                NguoiThaoTac = string.IsNullOrWhiteSpace(dk.NguoiThaoTac) ? null : $"%{dk.NguoiThaoTac.Trim()}%",
                HanhDong = string.IsNullOrWhiteSpace(dk.HanhDong) ? null : dk.HanhDong.Trim(),
                dk.TuNgay,
                dk.DenNgay,
                BoQua = (long)(dk.Trang - 1) * dk.SoDong,
                dk.SoDong
            };

            using var ketQua = await conn.QueryMultipleAsync(sql, thamSo);
            var tong = await ketQua.ReadSingleAsync<int>();
            var danhSach = await ketQua.ReadAsync<NhatKyHeThong>();
            return (danhSach, tong);
        }
    }
}