using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class DangKyRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [MaxLength(255)]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [MinLength(8, ErrorMessage = "Mật khẩu tối thiểu 8 ký tự")]
        [MaxLength(100)]
        public string MatKhau { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [MaxLength(150)]
        public string HoTen { get; set; } = "";

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [MaxLength(20)]
        public string? SoDienThoai { get; set; }
    }

    public class DangNhapRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        public string MatKhau { get; set; } = "";
    }

    public class LamMoiTokenRequest
    {
        [Required(ErrorMessage = "Thiếu refresh token")]
        public string RefreshToken { get; set; } = "";
    }

    public class ThongTinTaiKhoan
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string VaiTro { get; set; } = "";
    }

    public class KetQuaDangNhap
    {
        public string AccessToken { get; set; } = "";
        public DateTime AccessTokenHetHan { get; set; }
        public string RefreshToken { get; set; } = "";
        public DateTime RefreshTokenHetHan { get; set; }
        public ThongTinTaiKhoan TaiKhoan { get; set; } = new();
    }
    public class QuenMatKhauRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; } = "";
    }

    public class DatLaiMatKhauRequest
    {
        [Required(ErrorMessage = "Thiếu mã đặt lại mật khẩu")]
        public string Token { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
        [MinLength(8, ErrorMessage = "Mật khẩu tối thiểu 8 ký tự")]
        public string MatKhauMoi { get; set; } = "";
    }
}