using Model;

namespace BLL.Interfaces
{
    public interface IGiayChungNhanBusiness
    {
        Task<IEnumerable<GiayChungNhanChiTiet>> LayTheoLoAsync(int loId);
        Task<(Stream NoiDung, string KieuTep)> MoTepAsync(int loId, int id);
        Task<GiayChungNhanChiTiet> ThemAsync(int loId, ThemGiayChungNhanRequest yc, Stream noiDung, string tenTepGoc);
        Task XoaAsync(int loId, int id);
    }
}