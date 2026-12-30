using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class TimKiemTrangTraiRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Trang phải từ 1 trở lên")]
        public int Trang { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Số dòng mỗi trang từ 1 đến 100")]
        public int SoDong { get; set; } = 20;

        public string? TuKhoa { get; set; }          // mã, tên trang trại hoặc tên chủ
        public string? Tinh { get; set; }
        public int? ChuTrangTraiId { get; set; }     // Admin lọc theo chủ; nông dân bị BLL ghi đè bằng Id của mình
        public string? SapXep { get; set; }   // ten, ten_giam, dien_tich, dien_tich_giam
    }

    public class LuuTrangTraiRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập tên trang trại")]
        [MaxLength(200, ErrorMessage = "Tên tối đa 200 ký tự")]
        public string Ten { get; set; } = "";

        // Admin bắt buộc chọn; nông dân gửi gì cũng bị bỏ qua, chủ luôn là chính mình
        public int? ChuTrangTraiId { get; set; }

        [MaxLength(300, ErrorMessage = "Địa chỉ tối đa 300 ký tự")]
        public string? DiaChi { get; set; }

        [MaxLength(100, ErrorMessage = "Tỉnh/thành tối đa 100 ký tự")]
        public string? Tinh { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Diện tích phải lớn hơn 0")]
        public decimal? DienTichHa { get; set; }
    }

    public class TrangTraiChiTiet
    {
        public int Id { get; set; }
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public int ChuTrangTraiId { get; set; }
        public string? TenChuTrangTrai { get; set; }
        public string? EmailChuTrangTrai { get; set; }
        public string? DiaChi { get; set; }
        public string? Tinh { get; set; }
        public decimal? DienTichHa { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }
}