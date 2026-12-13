namespace BLL
{
    public class NghiepVuException(int maTrangThai, string thongBao) : Exception(thongBao)
    {
        public int MaTrangThai { get; } = maTrangThai;
    }
}