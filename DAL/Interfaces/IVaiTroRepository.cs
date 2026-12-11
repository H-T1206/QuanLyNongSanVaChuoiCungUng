using Model;

namespace DAL
{
    public interface IVaiTroRepository
    {
        Task<IReadOnlyList<VaiTro>> LayTatCaAsync();
    }
}