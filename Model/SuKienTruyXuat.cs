namespace Model
{
    // Một chặng trong hành trình của lô
    public class SuKienTruyXuat
    {
        public string LoaiSuKien { get; set; } = "";      // DANG_KY, KIEM_DINH, NHAP_KHO...
        public DateTime ThoiGian { get; set; }
        public string? NguoiThucHien { get; set; }        // JOIN TaiKhoan
        public string? DiaDiem { get; set; }
        public string? MoTa { get; set; }
    }
}