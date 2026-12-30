using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class TimKiemDoiTacRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Trang phải từ 1 trở lên")]
        public int Trang { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Số dòng mỗi trang từ 1 đến 100")]
        public int SoDong { get; set; } = 20;

        public string? TuKhoa { get; set; }        // mã, tên, số điện thoại
        public bool? CoTaiKhoan { get; set; }      // true: đã gán tài khoản, false: chưa gán
        public string? SapXep { get; set; }        // ten, ten_giam
    }

    // Dùng chung cho thêm (POST) và sửa (PUT)
    public class LuuDoiTacRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [MaxLength(200, ErrorMessage = "Tên tối đa 200 ký tự")]
        public string Ten { get; set; } = "";

        public int? TaiKhoanQuanLyId { get; set; }   // có thể gán sau

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        [MaxLength(300, ErrorMessage = "Địa chỉ tối đa 300 ký tự")]
        public string DiaChi { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại gồm 10 số, bắt đầu bằng 0")]
        public string SoDienThoai { get; set; } = "";

        [MaxLength(150, ErrorMessage = "Người liên hệ tối đa 150 ký tự")]
        public string? NguoiLienHe { get; set; }
    }

    public class DoiTacChiTiet
    {
        public int Id { get; set; }
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public int? TaiKhoanQuanLyId { get; set; }
        public string? TenTaiKhoan { get; set; }
        public string? EmailTaiKhoan { get; set; }
        public string? DiaChi { get; set; }
        public string? SoDienThoai { get; set; }
        public string? NguoiLienHe { get; set; }
        public DateTime NgayTao { get; set; }
    }
}