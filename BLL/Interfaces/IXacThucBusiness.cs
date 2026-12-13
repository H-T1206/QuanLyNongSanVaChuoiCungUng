using Model;

namespace BLL
{
    public interface IXacThucBusiness
    {
        Task<ThongTinTaiKhoan> DangKyAsync(DangKyRequest yeuCau);
        Task<KetQuaDangNhap> DangNhapAsync(DangNhapRequest yeuCau);
        Task<KetQuaDangNhap> LamMoiTokenAsync(string refreshToken);
        Task DangXuatAsync(int taiKhoanId, string refreshToken);
        Task TaoAdminMacDinhAsync(string email, string matKhau, string hoTen);
    }
}