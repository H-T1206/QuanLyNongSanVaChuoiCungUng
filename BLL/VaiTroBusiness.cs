using DAL;
using Model;

namespace BLL
{
    public class VaiTroBusiness(IVaiTroRepository repo) : IVaiTroBusiness
    {
        public Task<IReadOnlyList<VaiTro>> LayTatCaAsync() => repo.LayTatCaAsync();
    }
}