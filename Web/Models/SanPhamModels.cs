using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    // ---------- Dữ liệu API trả về ----------

    public class SanPhamChiTiet
    {
        public int Id { get; set; }
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string? NhomSanPham { get; set; }
        public string DonViTinh { get; set; } = "";
        public int SoNgayBaoQuan { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }

    // ---------- Dữ liệu của form ----------

    public class TimKiemSanPhamViewModel
    {
        public string? TuKhoa { get; set; }
        public string? Nhom { get; set; }
        public int Trang { get; set; } = 1;
    }

    public class DanhSachSanPhamViewModel
    {
        public TimKiemSanPhamViewModel DieuKien { get; set; } = new();
        public KetQuaPhanTrang<SanPhamChiTiet> KetQua { get; set; } = new();
    }

    // Dùng chung cho thêm và sửa: Id null = thêm mới
    public class LuuSanPhamViewModel
    {
        public int? Id { get; set; }
        public string? Ma { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(150, ErrorMessage = "Tên tối đa 150 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string Ten { get; set; } = "";

        [StringLength(50)]
        [Display(Name = "Nhóm")]
        public string? NhomSanPham { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn đơn vị tính")]
        [StringLength(20)]
        [Display(Name = "Đơn vị tính")]
        public string DonViTinh { get; set; } = "kg";

        [Range(1, 3650, ErrorMessage = "Số ngày bảo quản từ 1 đến 3650")]
        [Display(Name = "Số ngày bảo quản")]
        public int SoNgayBaoQuan { get; set; } = 7;
    }

    // Danh sách chọn sẵn: tránh gõ "Qua" thay vì "Quả" như lúc test Postman
    public static class SanPhamHienThi
    {
        public static readonly string[] Nhom = ["Rau", "Quả", "Củ", "Hạt", "Nấm", "Khác"];
        public static readonly string[] DonViTinh = ["kg", "tấn", "tạ", "bó", "quả", "thùng"];
    }
}