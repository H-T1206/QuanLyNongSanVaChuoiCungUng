using Model;

namespace BLL.Interfaces
{
    public interface IDoiTacBusiness
    {
        Task<KetQuaPhanTrang<DoiTacChiTiet>> TimKiemAsync(LoaiDoiTac loai, TimKiemDoiTacRequest dk);
        Task<DoiTacChiTiet> LayTheoIdAsync(LoaiDoiTac loai, int id);
        Task<DoiTacChiTiet> ThemAsync(LoaiDoiTac loai, LuuDoiTacRequest yc);
        Task CapNhatAsync(LoaiDoiTac loai, int id, LuuDoiTacRequest yc);
        Task XoaAsync(LoaiDoiTac loai, int id);
    }
}