using Model;

namespace DAL
{
    public interface ISanPhamRepository
    {
        Task<(IEnumerable<SanPham> DanhSach, int TongSoBanGhi)> TimKiemAsync(TimKiemSanPhamRequest dieuKien);
        Task<IEnumerable<SanPham>> LayTatCaAsync();
        Task<SanPham?> LayTheoIdAsync(int id);
        Task<bool> TenDaTonTaiAsync(string ten, int? boQuaId);
        Task<int> ThemAsync(SanPham sanPham);
        Task CapNhatAsync(SanPham sanPham);
        Task XoaMemAsync(int id, int nguoiXoa);
    }
}