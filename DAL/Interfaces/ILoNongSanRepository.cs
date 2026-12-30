using Model;

namespace DAL
{
    public interface ILoNongSanRepository
    {
        // nongDanId có giá trị thì chỉ lấy lô của nông dân đó
        Task<(IEnumerable<LoNongSan> DanhSach, int TongSoBanGhi)> TimKiemAsync(TimKiemLoNongSanRequest dk, int? nongDanId);
        Task<LoNongSan?> LayTheoIdAsync(int id);
        Task<IEnumerable<SuKienTruyXuat>> LayHanhTrinhAsync(int id);
        Task<int> ThemAsync(LoNongSan lo, string diaDiem);
        Task<bool> CapNhatAsync(LoNongSan lo, string diaDiem);
    }
}