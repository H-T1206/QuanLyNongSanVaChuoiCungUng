using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface ITaiKhoanBusiness
    {
        Task<KetQuaPhanTrang<TaiKhoanChiTiet>> TimKiemAsync(TimKiemTaiKhoanRequest dieuKien);
        Task<TaiKhoanChiTiet> LayTheoIdAsync(int id);
        Task<TaiKhoanChiTiet> TaoAsync(TaoTaiKhoanRequest yeuCau);
        Task KhoaAsync(int id);
        Task MoKhoaAsync(int id);
        Task DoiVaiTroAsync(int id, DoiVaiTroRequest yeuCau);
    }
}
