namespace Model
{
    // Ánh xạ bảng LoNongSan, kèm vài cột lấy từ bảng khác để hiển thị
    public class LoNongSan
    {
        public int Id { get; set; }
        public string Ma { get; set; } = "";
        public int TrangTraiId { get; set; }
        public string TenTrangTrai { get; set; } = "";    // JOIN TrangTrai
        public int ChuTrangTraiId { get; set; }           // JOIN TrangTrai, để biết lô của nông dân nào
        public string TenChuTrangTrai { get; set; } = ""; // JOIN TaiKhoan
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = "";      // JOIN SanPham
        public string DonViTinh { get; set; } = "";       // JOIN SanPham
        public DateTime NgayThuHoach { get; set; }
        public decimal SoLuong { get; set; }
        public DateTime HanSuDung { get; set; }
        public string TrangThai { get; set; } = "";
        public string? GhiChu { get; set; }
        public DateTime NgayTao { get; set; }
        public int? NguoiTao { get; set; }
        public int? NguoiCapNhat { get; set; }
    }
}