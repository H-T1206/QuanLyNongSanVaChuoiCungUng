using BLL.Interfaces;
using DAL;
using Model;

namespace BLL
{
    public class SanPhamBusiness(
        ISanPhamRepository repo,
        IBoNhoDem boNhoDem,
        INhatKyBusiness nhatKy,
        INguoiDungHienTai nguoiDung) : ISanPhamBusiness
    {
        private const string TenBang = "SanPham";
        private const string KhoaCache = "san-pham:tat-ca";
        private static readonly TimeSpan ThoiHanCache = TimeSpan.FromMinutes(30);

        // ---------- Đọc ----------

        public async Task<KetQuaPhanTrang<SanPhamChiTiet>> TimKiemAsync(TimKiemSanPhamRequest dk)
        {
            var (danhSach, tong) = await repo.TimKiemAsync(dk);
            return new KetQuaPhanTrang<SanPhamChiTiet>
            {
                DuLieu = danhSach.Select(ChuyenChiTiet).ToList(),
                Trang = dk.Trang,
                SoDong = dk.SoDong,
                TongSoBanGhi = tong
            };
        }

        public async Task<List<SanPhamRutGon>> LayTatCaAsync()
        {
            // 1. Có trong cache thì trả luôn, không đụng SQL
            var tuCache = await boNhoDem.LayAsync<List<SanPhamRutGon>>(KhoaCache);
            if (tuCache is not null) return tuCache;

            // 2. Chưa có → đọc SQL rồi lưu vào cache cho lần sau
            var danhSach = (await repo.LayTatCaAsync()).Select(ChuyenRutGon).ToList();
            await boNhoDem.LuuAsync(KhoaCache, danhSach, ThoiHanCache);
            return danhSach;
        }

        public async Task<SanPhamChiTiet> LayTheoIdAsync(int id)
            => ChuyenChiTiet(await LayHoacBao404Async(id));

        // ---------- Ghi (chỉ Admin, controller đã chặn) ----------

        public async Task<SanPhamChiTiet> ThemAsync(LuuSanPhamRequest yeuCau)
        {
            var sanPham = ChuanHoa(new SanPham(), yeuCau);
            if (await repo.TenDaTonTaiAsync(sanPham.Ten, null))
                throw new NghiepVuException(409, $"Sản phẩm \"{sanPham.Ten}\" đã tồn tại");

            sanPham.NguoiTao = IdNguoiDung();
            var id = await repo.ThemAsync(sanPham);
            var daLuu = await LayHoacBao404Async(id);   // đọc lại để có mã SP-xxxx và ngày tạo

            await nhatKy.GhiAsync("THEM_SAN_PHAM", TenBang, id.ToString(), null, AnhChup(daLuu));
            await boNhoDem.XoaAsync(KhoaCache);
            return ChuyenChiTiet(daLuu);
        }

        public async Task CapNhatAsync(int id, LuuSanPhamRequest yeuCau)
        {
            var sanPham = await LayHoacBao404Async(id);
            var truocKhiSua = AnhChup(sanPham);

            ChuanHoa(sanPham, yeuCau);
            if (await repo.TenDaTonTaiAsync(sanPham.Ten, id))
                throw new NghiepVuException(409, $"Sản phẩm \"{sanPham.Ten}\" đã tồn tại");

            sanPham.NguoiCapNhat = IdNguoiDung();
            await repo.CapNhatAsync(sanPham);

            await nhatKy.GhiAsync("SUA_SAN_PHAM", TenBang, id.ToString(), truocKhiSua, AnhChup(sanPham));
            await boNhoDem.XoaAsync(KhoaCache);
        }

        public async Task XoaAsync(int id)
        {
            var sanPham = await LayHoacBao404Async(id);

            await repo.XoaMemAsync(id, IdNguoiDung());

            await nhatKy.GhiAsync("XOA_SAN_PHAM", TenBang, id.ToString(), AnhChup(sanPham), null);
            await boNhoDem.XoaAsync(KhoaCache);
        }

        // ---------- Hàm phụ ----------

        private int IdNguoiDung() => nguoiDung.Id
            ?? throw new NghiepVuException(401, "Chưa đăng nhập");

        private async Task<SanPham> LayHoacBao404Async(int id)
            => await repo.LayTheoIdAsync(id)
               ?? throw new NghiepVuException(404, "Không tìm thấy sản phẩm");

        // Cắt khoảng trắng thừa, ô trống thì thành null
        private static SanPham ChuanHoa(SanPham sp, LuuSanPhamRequest yc)
        {
            sp.Ten = yc.Ten.Trim();
            sp.NhomSanPham = string.IsNullOrWhiteSpace(yc.NhomSanPham) ? null : yc.NhomSanPham.Trim();
            sp.DonViTinh = yc.DonViTinh.Trim();
            sp.SoNgayBaoQuan = yc.SoNgayBaoQuan;
            return sp;
        }

        // Những trường đưa vào nhật ký (giá trị trước / sau)
        private static object AnhChup(SanPham sp) => new
        {
            sp.Ma,
            sp.Ten,
            sp.NhomSanPham,
            sp.DonViTinh,
            sp.SoNgayBaoQuan
        };

        private static SanPhamChiTiet ChuyenChiTiet(SanPham sp) => new()
        {
            Id = sp.Id,
            Ma = sp.Ma,
            Ten = sp.Ten,
            NhomSanPham = sp.NhomSanPham,
            DonViTinh = sp.DonViTinh,
            SoNgayBaoQuan = sp.SoNgayBaoQuan,
            NgayTao = sp.NgayTao,
            NgayCapNhat = sp.NgayCapNhat
        };

        private static SanPhamRutGon ChuyenRutGon(SanPham sp) => new()
        {
            Id = sp.Id,
            Ma = sp.Ma,
            Ten = sp.Ten,
            DonViTinh = sp.DonViTinh,
            SoNgayBaoQuan = sp.SoNgayBaoQuan
        };
    }
}