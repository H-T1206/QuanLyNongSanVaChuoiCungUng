namespace DAL
{
    // Bộ nhớ đệm (cache). Lớp cài đặt hiện tại dùng Redis
    public interface IBoNhoDem
    {
        Task<T?> LayAsync<T>(string khoa);
        Task LuuAsync<T>(string khoa, T giaTri, TimeSpan thoiHan);
        Task XoaAsync(string khoa);
    }
}