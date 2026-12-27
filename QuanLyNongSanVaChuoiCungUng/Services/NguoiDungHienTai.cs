using BLL;
using BLL.Interfaces;

namespace API.Services
{
    // Đọc người đang gọi API từ HttpContext: Id lấy từ claim "sub" trong JWT, IP lấy từ kết nối
    public class NguoiDungHienTai(IHttpContextAccessor accessor) : INguoiDungHienTai
    {
        public int? Id =>
            int.TryParse(accessor.HttpContext?.User.FindFirst("sub")?.Value, out var id) ? id : null;

        public string? DiaChiIP =>
            accessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
        public string? VaiTro =>
            accessor.HttpContext?.User.FindFirst("role")?.Value;
    }
}