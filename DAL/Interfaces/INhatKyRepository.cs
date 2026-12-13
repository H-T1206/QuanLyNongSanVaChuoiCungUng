using Model;

namespace DAL
{
    public interface INhatKyRepository
    {
        Task GhiAsync(NhatKyHeThong nhatKy);
        Task<(IEnumerable<NhatKyHeThong> DanhSach, int TongSoBanGhi)> TimKiemAsync(TimKiemNhatKyRequest dieuKien);
    }
}