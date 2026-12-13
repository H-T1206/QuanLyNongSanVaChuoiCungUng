using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class NhatKyHeThong
    {
        public long Id { get; set; }
        public int? TaiKhoanId { get; set; }
        public string? EmailNguoiThaoTac { get; set; }   // lấy bằng JOIN khi xem, không có cột riêng
        public string HanhDong { get; set; } = "";
        public string? TenBang { get; set; }
        public string? IdBanGhi { get; set; }
        public string? GiaTriCu { get; set; }
        public string? GiaTriMoi { get; set; }
        public string? DiaChiIP { get; set; }
        public DateTime NgayTao { get; set; }
    }
}
