using Model;

namespace BLL.Interfaces
{
    public interface ILoNongSanBusiness
    {
        Task<KetQuaPhanTrang<LoNongSanChiTiet>> TimKiemAsync(TimKiemLoNongSanRequest dk);
        Task<LoNongSanChiTiet> LayTheoIdAsync(int id);
        Task<IEnumerable<SuKienTruyXuat>> LayHanhTrinhAsync(int id);
        Task<LoNongSanChiTiet> DangKyAsync(LuuLoNongSanRequest yc);
        Task CapNhatAsync(int id, LuuLoNongSanRequest yc);
    }
}