namespace Model
{
    public class CauHinhEmail
    {
        public string SmtpHost { get; set; } = "localhost";
        public int SmtpPort { get; set; } = 1025;
        public string NguoiGui { get; set; } = "no-reply@agrisupply.vn";
        public string TenNguoiGui { get; set; } = "Agri Supply Chain";
    }
}