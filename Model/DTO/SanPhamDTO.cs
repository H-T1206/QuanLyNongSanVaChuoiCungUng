using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class TimKiemSanPhamRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Trang phải từ 1 trở lên")]
        public int Trang { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Số dòng mỗi trang từ 1 đến 100")]
        public int SoDong { get; set; } = 20;

        public string? TuKhoa { get; set; }   // tìm theo mã hoặc tên
        public string? Nhom { get; set; }     // Rau, Củ, Quả, Hạt...
        public string? SapXep { get; set; }   // ten, ten_giam, bao_quan, bao_quan_giam
    }

    // Dùng chung cho cả thêm (POST) và sửa (PUT)
    public class LuuSanPhamRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [MaxLength(150, ErrorMessage = "Tên tối đa 150 ký tự")]
        public string Ten { get; set; } = "";

        [MaxLength(50, ErrorMessage = "Nhóm tối đa 50 ký tự")]
        public string? NhomSanPham { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập đơn vị tính")]
        [MaxLength(20, ErrorMessage = "Đơn vị tính tối đa 20 ký tự")]
        public string DonViTinh { get; set; } = "kg";

        [Range(1, 3650, ErrorMessage = "Số ngày bảo quản từ 1 đến 3650")]
        public int SoNgayBaoQuan { get; set; }
    }

    // Trả về khi xem danh sách, xem chi tiết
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

    // Bản gọn cho ô chọn sản phẩm (được cache)
    public class SanPhamRutGon
    {
        public int Id { get; set; }
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        public int SoNgayBaoQuan { get; set; }
    }
}