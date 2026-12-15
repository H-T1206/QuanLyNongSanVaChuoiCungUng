namespace Web.Models
{
    // Kết quả của một lần gọi API: controller chỉ cần xem ThanhCong rồi lấy DuLieu hoặc ThongBao
    public class KetQuaApi<T>
    {
        public bool ThanhCong { get; init; }
        public int MaTrangThai { get; init; }
        public T? DuLieu { get; init; }
        public string? ThongBao { get; init; }                                   // title của ProblemDetails
        public Dictionary<string, string[]> LoiTheoTruong { get; init; } = new(); // errors của lỗi 400

        public static KetQuaApi<T> OK(int ma, T? duLieu) => new() { ThanhCong = true, MaTrangThai = ma, DuLieu = duLieu };

        public static KetQuaApi<T> Loi(int ma, string? thongBao, Dictionary<string, string[]>? loi = null)
            => new() { ThanhCong = false, MaTrangThai = ma, ThongBao = thongBao, LoiTheoTruong = loi ?? new() };
    }

    // Đọc JSON lỗi ProblemDetails mà API trả về
    public class ChiTietLoiApi
    {
        public string? Title { get; set; }
        public int? Status { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}