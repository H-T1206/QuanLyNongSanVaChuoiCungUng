using Model;

namespace DAL
{
    public interface ITokenLamMoiRepository
    {
        Task ThemAsync(TokenLamMoi token);
        Task<TokenLamMoi?> LayTheoBamAsync(string tokenBam);
        Task<bool> DoiTokenAsync(long idTokenCu, TokenLamMoi tokenMoi);
        Task ThuHoiAsync(long id);
        Task ThuHoiTatCaAsync(int taiKhoanId);
    }
}