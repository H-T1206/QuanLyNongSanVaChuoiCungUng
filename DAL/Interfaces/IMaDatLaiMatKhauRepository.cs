namespace DAL
{
    public interface IMaDatLaiMatKhauRepository
    {
        Task LuuAsync(string maBam, int taiKhoanId, TimeSpan thoiHan);
        Task<int?> LayVaXoaAsync(string maBam);   // lấy xong xoá luôn → mỗi mã dùng 1 lần
    }
}