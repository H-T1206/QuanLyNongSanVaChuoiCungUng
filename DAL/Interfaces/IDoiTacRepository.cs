using Model;

namespace DAL
{
    public interface IDoiTacRepository
    {
        Task<(IEnumerable<DoiTac> DanhSach, int TongSoBanGhi)> TimKiemAsync(LoaiDoiTac loai, TimKiemDoiTacRequest dk);
        Task<DoiTac?> LayTheoIdAsync(LoaiDoiTac loai, int id);
        Task<bool> TenDaTonTaiAsync(LoaiDoiTac loai, string ten, int? boQuaId);
        Task<bool> TaiKhoanDaDuocGanAsync(LoaiDoiTac loai, int taiKhoanId, int? boQuaId);
        Task<bool> DangDuocDungAsync(LoaiDoiTac loai, int id);
        Task<int> ThemAsync(LoaiDoiTac loai, DoiTac dt);
        Task CapNhatAsync(LoaiDoiTac loai, DoiTac dt);
        Task XoaMemAsync(LoaiDoiTac loai, int id, int nguoiXoa);
    }
}