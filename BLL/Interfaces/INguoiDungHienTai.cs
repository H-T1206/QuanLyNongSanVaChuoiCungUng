using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    // Người đang gọi API. Lớp API cài đặt từ HttpContext; test dùng Mock.
    public interface INguoiDungHienTai
    {
        int? Id { get; }          // null nếu chưa đăng nhập
        string? VaiTro { get; }   // ADMIN, NONG_DAN... lấy từ claim "role" trong JWT
        string? DiaChiIP { get; }
    }
}
