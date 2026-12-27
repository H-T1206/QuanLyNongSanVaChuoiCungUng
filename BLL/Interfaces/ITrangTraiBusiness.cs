using Model;

namespace BLL.Interfaces
{
    public interface ITrangTraiBusiness
    {
        Task<KetQuaPhanTrang<TrangTraiChiTiet>> TimKiemAsync(TimKiemTrangTraiRequest dieuKien);
        Task<TrangTraiChiTiet> LayTheoIdAsync(int id);
        Task<TrangTraiChiTiet> ThemAsync(LuuTrangTraiRequest yeuCau);
        Task CapNhatAsync(int id, LuuTrangTraiRequest yeuCau);
        Task XoaAsync(int id);
    }
}