using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface INhatKyBusiness
    {
        Task GhiAsync(string hanhDong, string? tenBang, string? idBanGhi, object? giaTriCu, object? giaTriMoi);
        Task<KetQuaPhanTrang<NhatKyHeThong>> TimKiemAsync(TimKiemNhatKyRequest dieuKien);
    }
}
