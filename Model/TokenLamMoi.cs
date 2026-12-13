namespace Model
{
    public class TokenLamMoi
    {
        public long Id { get; set; }
        public int TaiKhoanId { get; set; }
        public string TokenBam { get; set; } = "";
        public DateTime HetHanLuc { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? ThuHoiLuc { get; set; }
        public string? TokenThayThe { get; set; }
    }
}