using Model;

namespace BLL
{
    public interface ISanPhamBusiness
    {
        Task<KetQuaPhanTrang<SanPhamChiTiet>> TimKiemAsync(TimKiemSanPhamRequest dieuKien);
        Task<List<SanPhamRutGon>> LayTatCaAsync();
        Task<SanPhamChiTiet> LayTheoIdAsync(int id);
        Task<SanPhamChiTiet> ThemAsync(LuuSanPhamRequest yeuCau);
        Task CapNhatAsync(int id, LuuSanPhamRequest yeuCau);
        Task XoaAsync(int id);
    }
}