namespace Model
{
    // Một đại lý hoặc một siêu thị
    public class DoiTac
    {
        public int Id { get; set; }
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public int? TaiKhoanQuanLyId { get; set; }
        public string? TenTaiKhoan { get; set; }      // JOIN TaiKhoan, chỉ để hiển thị
        public string? EmailTaiKhoan { get; set; }    // JOIN TaiKhoan
        public string? DiaChi { get; set; }
        public string? SoDienThoai { get; set; }
        public string? NguoiLienHe { get; set; }
        public DateTime NgayTao { get; set; }
        public int? NguoiTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public int? NguoiCapNhat { get; set; }
    }
}