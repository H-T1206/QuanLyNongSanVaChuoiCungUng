using Model;

namespace DAL
{
    public interface ITaiKhoanRepository
    {
        Task<TaiKhoan?> LayTheoEmailAsync(string email);
        Task<TaiKhoan?> LayTheoIdAsync(int id);
        Task<bool> EmailDaTonTaiAsync(string email);
        Task<bool> CoTaiKhoanVaiTroAsync(byte vaiTroId);
        Task<int> ThemAsync(TaiKhoan taiKhoan);
        Task CapNhatLanDangNhapAsync(int id, DateTime thoiGian);
        Task CapNhatMatKhauAsync(int id, string matKhauBam);
    }
}