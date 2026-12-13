using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class TimKiemTaiKhoanRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Trang phải từ 1 trở lên")]
        public int Trang { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Số dòng mỗi trang từ 1 đến 100")]
        public int SoDong { get; set; } = 20;

        public string? TuKhoa { get; set; }     // tìm theo email hoặc họ tên
        public string? VaiTro { get; set; }     // ADMIN, NONG_DAN, DAI_LY, SIEU_THI
        public bool? BiKhoa { get; set; }
    }

    public class TaiKhoanChiTiet
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string? SoDienThoai { get; set; }
        public string VaiTro { get; set; } = "";
        public bool BiKhoa { get; set; }
        public bool DaDatMatKhau { get; set; }  // false = tài khoản Admin tạo, người dùng chưa kích hoạt
        public DateTime? LanDangNhapCuoi { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class TaoTaiKhoanRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [MaxLength(255)]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [MaxLength(150)]
        public string HoTen { get; set; } = "";

        [MaxLength(20)]
        public string? SoDienThoai { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [RegularExpression("^(ADMIN|NONG_DAN|DAI_LY|SIEU_THI)$",
            ErrorMessage = "Vai trò phải là ADMIN, NONG_DAN, DAI_LY hoặc SIEU_THI")]
        public string VaiTro { get; set; } = "";
    }

    public class DoiVaiTroRequest
    {
        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [RegularExpression("^(ADMIN|NONG_DAN|DAI_LY|SIEU_THI)$",
            ErrorMessage = "Vai trò phải là ADMIN, NONG_DAN, DAI_LY hoặc SIEU_THI")]
        public string VaiTro { get; set; } = "";
    }
}