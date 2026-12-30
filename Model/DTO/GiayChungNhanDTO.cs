using System.ComponentModel.DataAnnotations;

namespace Model
{
    // Thông tin gửi kèm tệp
    public class ThemGiayChungNhanRequest
    {
        [Required(ErrorMessage = "Vui lòng chọn loại chứng nhận")]
        [MaxLength(50, ErrorMessage = "Loại chứng nhận tối đa 50 ký tự")]
        public string Loai { get; set; } = "";

        [MaxLength(50, ErrorMessage = "Số hiệu tối đa 50 ký tự")]
        public string? SoHieu { get; set; }

        [MaxLength(200, ErrorMessage = "Nơi cấp tối đa 200 ký tự")]
        public string? NoiCap { get; set; }

        public DateOnly? NgayCap { get; set; }
    }

    public class GiayChungNhanChiTiet
    {
        public int Id { get; set; }
        public string Loai { get; set; } = "";
        public string? SoHieu { get; set; }
        public string? NoiCap { get; set; }
        public DateOnly? NgayCap { get; set; }
        public string DinhDang { get; set; } = "";      // pdf, jpg, png
        public DateTime NgayTao { get; set; }
    }
}