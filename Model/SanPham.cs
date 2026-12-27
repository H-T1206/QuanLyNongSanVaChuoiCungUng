namespace Model
{
    // Ánh xạ bảng SanPham
    public class SanPham
    {
        public int Id { get; set; }
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string? NhomSanPham { get; set; }
        public string DonViTinh { get; set; } = "kg";
        public int SoNgayBaoQuan { get; set; }
        public DateTime NgayTao { get; set; }
        public int? NguoiTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public int? NguoiCapNhat { get; set; }
    }
}