using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class TimKiemLoNongSanRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Trang phải từ 1 trở lên")]
        public int Trang { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Số dòng mỗi trang từ 1 đến 100")]
        public int SoDong { get; set; } = 20;

        public string? TuKhoa { get; set; }        // mã lô, tên sản phẩm, tên trang trại
        public string? TrangThai { get; set; }
        public int? SanPhamId { get; set; }
        public int? TrangTraiId { get; set; }
        public DateOnly? TuNgay { get; set; }      // lọc theo ngày thu hoạch
        public DateOnly? DenNgay { get; set; }
        public string? SapXep { get; set; }        // han_su_dung, thu_hoach, so_luong_giam
    }

    // Dùng chung cho đăng ký (POST) và sửa (PUT)
    // Mã lô, hạn sử dụng, trạng thái do hệ thống tự tính nên không có ở đây
    public class LuuLoNongSanRequest
    {
        [Required(ErrorMessage = "Vui lòng chọn trang trại")]
        public int? TrangTraiId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn sản phẩm")]
        public int? SanPhamId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày thu hoạch")]
        public DateOnly? NgayThuHoach { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(0.01, 1000000, ErrorMessage = "Số lượng phải lớn hơn 0 và không quá 1.000.000")]
        public decimal? SoLuong { get; set; }

        [MaxLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự")]
        public string? GhiChu { get; set; }
    }

    public class LoNongSanChiTiet
    {
        public int Id { get; set; }
        public string Ma { get; set; } = "";
        public int TrangTraiId { get; set; }
        public string TenTrangTrai { get; set; } = "";
        public string TenChuTrangTrai { get; set; } = "";
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        public DateOnly NgayThuHoach { get; set; }
        public decimal SoLuong { get; set; }
        public DateOnly HanSuDung { get; set; }
        public string TrangThai { get; set; } = "";
        public string? GhiChu { get; set; }
        public DateTime NgayTao { get; set; }
    }
}