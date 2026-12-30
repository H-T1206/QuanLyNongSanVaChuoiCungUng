using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class TimKiemNhatKyRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Trang phải từ 1 trở lên")]
        public int Trang { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Số dòng mỗi trang từ 1 đến 100")]
        public int SoDong { get; set; } = 20;

        public string? TenBang { get; set; }    // vd TaiKhoan
        public string? IdBanGhi { get; set; }   // vd 5
        public int? TaiKhoanId { get; set; }    // người thao tác
        public string? NguoiThaoTac { get; set; }   // một phần email, vd "admin"
        public string? HanhDong { get; set; }       // vd KHOA_TAI_KHOAN
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
    }
}