using Model;

namespace DAL
{
    public interface IGiayChungNhanRepository
    {
        Task<IEnumerable<GiayChungNhan>> LayTheoLoAsync(int loId);
        Task<GiayChungNhan?> LayTheoIdAsync(int loId, int id);
        Task<int> ThemAsync(GiayChungNhan gcn);
        Task XoaMemAsync(int id, int nguoiXoa);
    }
}