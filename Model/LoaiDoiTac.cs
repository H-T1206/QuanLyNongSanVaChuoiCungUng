namespace Model
{
    // Bảng DaiLy và SieuThi có cột giống hệt nhau nên dùng chung code.
    // Lớp này giữ những chỗ khác nhau giữa hai loại.
    public class LoaiDoiTac
    {
        public string Bang { get; private init; } = "";      // tên bảng trong SQL
        public string TienToMa { get; private init; } = "";  // DL-0001, ST-0001
        public string VaiTro { get; private init; } = "";    // vai trò của tài khoản quản lý
        public string Ten { get; private init; } = "";       // dùng trong câu thông báo

        public static readonly LoaiDoiTac DaiLy = new()
        { Bang = "DaiLy", TienToMa = "DL", VaiTro = VaiTroHeThong.DaiLy, Ten = "đại lý" };

        public static readonly LoaiDoiTac SieuThi = new()
        { Bang = "SieuThi", TienToMa = "ST", VaiTro = VaiTroHeThong.SieuThi, Ten = "siêu thị" };
    }
}