using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IMatKhauBusiness
    {
        Task QuenMatKhauAsync(QuenMatKhauRequest yeuCau);
        Task DatLaiMatKhauAsync(DatLaiMatKhauRequest yeuCau);
        Task GuiMaDatMatKhauAsync(TaiKhoan taiKhoan, bool laTaiKhoanMoi);  
    }
}
