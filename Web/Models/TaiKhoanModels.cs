using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    // ---------- Dữ liệu API trả về ----------

    public class KetQuaPhanTrang<T>
    {
        public List<T> DuLieu { get; set; } = [];
        public int Trang { get; set; } = 1;
        public int SoDong { get; set; }
        public int TongSoBanGhi { get; set; }
        public int TongSoTrang { get; set; }
    }

    public class TaiKhoanChiTiet
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string? SoDienThoai { get; set; }
        public string VaiTro { get; set; } = "";
        public bool BiKhoa { get; set; }
        public bool DaDatMatKhau { get; set; }
        public DateTime? LanDangNhapCuoi { get; set; }
        public DateTime NgayTao { get; set; }
    }

    // ---------- Dữ liệu của form ----------

    public class TimKiemTaiKhoanViewModel
    {
        public string? TuKhoa { get; set; }
        public string? VaiTro { get; set; }
        public bool? BiKhoa { get; set; }
        public int Trang { get; set; } = 1;
    }

    public class DanhSachTaiKhoanViewModel
    {
        public TimKiemTaiKhoanViewModel DieuKien { get; set; } = new();
        public KetQuaPhanTrang<TaiKhoanChiTiet> KetQua { get; set; } = new();
    }

    public class TaoTaiKhoanViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập họ tên hoặc tên đơn vị")]
        [Display(Name = "Họ tên / Tên đơn vị")]
        public string HoTen { get; set; } = "";

        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [Display(Name = "Vai trò")]
        public string VaiTro { get; set; } = "DAI_LY";
    }

    // ---------- Tên hiển thị của vai trò ----------

    public static class VaiTroHienThi
    {
        public static readonly Dictionary<string, string> Ten = new()
        {
            ["ADMIN"] = "Quản trị viên",
            ["NONG_DAN"] = "Nông dân",
            ["DAI_LY"] = "Đại lý",
            ["SIEU_THI"] = "Siêu thị"
        };

        public static string LayTen(string ma) => Ten.TryGetValue(ma, out var ten) ? ten : ma;
    }
}