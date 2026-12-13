namespace Model
{
    public class TaiKhoan
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string? MatKhauBam { get; set; }
        public string HoTen { get; set; } = "";
        public string? SoDienThoai { get; set; }
        public byte VaiTroId { get; set; }
        public string MaVaiTro { get; set; } = "";
        public bool BiKhoa { get; set; }
        public DateTime? LanDangNhapCuoi { get; set; }
        public DateTime NgayTao { get; set; }
        public int? NguoiTao { get; set; }
    }
}