namespace BLL.Interfaces
{
    // Lưu và đọc tệp người dùng tải lên
    public interface ILuuTruTep
    {
        Task<string> LuuAsync(Stream noiDung, string duoiTep);   // trả về tên tệp đã lưu
        Stream? Mo(string tenTep);                               // null nếu tệp không còn
        void Xoa(string tenTep);
    }
}