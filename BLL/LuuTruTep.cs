using BLL.Interfaces;

namespace BLL
{
    // Lưu tệp vào một thư mục trên máy chủ
    public class LuuTruTep(string thuMuc) : ILuuTruTep
    {
        public async Task<string> LuuAsync(Stream noiDung, string duoiTep)
        {
            Directory.CreateDirectory(thuMuc);   // chưa có thì tạo

            // Tự đặt tên mới, không dùng tên người dùng gửi lên: không trùng và không bị chèn đường dẫn lạ
            var tenTep = Guid.NewGuid().ToString("N") + duoiTep;
            using var tepMoi = File.Create(Path.Combine(thuMuc, tenTep));
            await noiDung.CopyToAsync(tepMoi);
            return tenTep;
        }

        public Stream? Mo(string tenTep)
        {
            var duongDan = Path.Combine(thuMuc, tenTep);
            return File.Exists(duongDan) ? File.OpenRead(duongDan) : null;
        }

        public void Xoa(string tenTep) => File.Delete(Path.Combine(thuMuc, tenTep));
    }
}