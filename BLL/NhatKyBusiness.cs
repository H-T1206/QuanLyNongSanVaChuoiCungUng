using BLL.Interfaces;
using DAL;
using Model;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace BLL
{
    public class NhatKyBusiness(INhatKyRepository repo, INguoiDungHienTai nguoiDung) : INhatKyBusiness
    {
        // Giữ nguyên chữ tiếng Việt trong JSON (không đổi thành \u1EA1...)
        private static readonly JsonSerializerOptions TuyChonJson =
            new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        public Task GhiAsync(string hanhDong, string? tenBang, string? idBanGhi, object? giaTriCu, object? giaTriMoi)
            => repo.GhiAsync(new NhatKyHeThong
            {
                TaiKhoanId = nguoiDung.Id,

                HanhDong = hanhDong,
                TenBang = tenBang,
                IdBanGhi = idBanGhi,
                GiaTriCu = giaTriCu is null ? null : JsonSerializer.Serialize(giaTriCu, TuyChonJson),
                GiaTriMoi = giaTriMoi is null ? null : JsonSerializer.Serialize(giaTriMoi, TuyChonJson),
                DiaChiIP = nguoiDung.DiaChiIP
            });

        public async Task<KetQuaPhanTrang<NhatKyHeThong>> TimKiemAsync(TimKiemNhatKyRequest dk)
        {
            var (danhSach, tong) = await repo.TimKiemAsync(dk);
            return new KetQuaPhanTrang<NhatKyHeThong>
            {
                DuLieu = danhSach,
                Trang = dk.Trang,
                SoDong = dk.SoDong,
                TongSoBanGhi = tong
            };
        }
    }
}