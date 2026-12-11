using Model;

namespace BLL
{
    public interface IVaiTroBusiness
    {
        Task<IReadOnlyList<VaiTro>> LayTatCaAsync();
    }
}