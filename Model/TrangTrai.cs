namespace Model
{
    public class TrangTrai
    {
        public int Id { get; set; }
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public int ChuTrangTraiId { get; set; }
        public string? TenChuTrangTrai { get; set; }     // JOIN TaiKhoan, chỉ để hiển thị
        public string? EmailChuTrangTrai { get; set; }   // JOIN TaiKhoan
        public string? DiaChi { get; set; }
        public string? Tinh { get; set; }
        public decimal? DienTichHa { get; set; }
        public DateTime NgayTao { get; set; }
        public int? NguoiTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public int? NguoiCapNhat { get; set; }
    }
}