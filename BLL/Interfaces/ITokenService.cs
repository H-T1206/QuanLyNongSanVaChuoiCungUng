using Model;

namespace BLL
{
    public interface ITokenService
    {
        (string Token, DateTime HetHan) TaoAccessToken(TaiKhoan taiKhoan);
        string TaoRefreshToken();
        string BamToken(string token);
    }
}