namespace Model
{
    // Ánh xạ bảng GiayChungNhan
    public class GiayChungNhan
    {
        public int Id { get; set; }
        public int LoNongSanId { get; set; }
        public string Loai { get; set; } = "";          // VietGAP, Hữu cơ, GlobalGAP...
        public string? SoHieu { get; set; }
        public string? NoiCap { get; set; }
        public DateTime? NgayCap { get; set; }
        public string DuongDanFile { get; set; } = "";  // tên tệp trong thư mục TepTaiLen
        public DateTime NgayTao { get; set; }
        public int? NguoiTao { get; set; }
    }
}