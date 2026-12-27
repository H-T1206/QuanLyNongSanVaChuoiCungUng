using Model;

namespace DAL
{
    public interface ITrangTraiRepository
    {
        Task<(IEnumerable<TrangTrai> DanhSach, int TongSoBanGhi)> TimKiemAsync(TimKiemTrangTraiRequest dk);
        Task<TrangTrai?> LayTheoIdAsync(int id);
        Task<bool> TenDaTonTaiAsync(string ten, int chuTrangTraiId, int? boQuaId);
        Task<bool> CoLoNongSanAsync(int id);
        Task<int> ThemAsync(TrangTrai tt);
        Task CapNhatAsync(TrangTrai tt);
        Task XoaMemAsync(int id, int nguoiXoa);
    }
}