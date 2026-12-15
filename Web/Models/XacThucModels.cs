namespace Web.Models
{
    // Bản sao phía Web của các DTO trong project Model (Web không tham chiếu Model)
    public class ThongTinTaiKhoan
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string VaiTro { get; set; } = "";
    }

    public class KetQuaDangNhap
    {
        public string AccessToken { get; set; } = "";
        public DateTime AccessTokenHetHan { get; set; }
        public string RefreshToken { get; set; } = "";
        public DateTime RefreshTokenHetHan { get; set; }
        public ThongTinTaiKhoan TaiKhoan { get; set; } = new();
    }
}