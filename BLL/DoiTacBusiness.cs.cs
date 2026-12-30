using BLL.Interfaces;
using DAL;
using Model;

namespace BLL
{
    public class DoiTacBusiness(
        IDoiTacRepository repo,
        ITaiKhoanRepository taiKhoanRepo,
        INhatKyBusiness nhatKy,
        INguoiDungHienTai nguoiDung) : IDoiTacBusiness
    {
        // ---------- Xem, tìm kiếm ----------

        public async Task<KetQuaPhanTrang<DoiTacChiTiet>> TimKiemAsync(LoaiDoiTac loai, TimKiemDoiTacRequest dk)
        {
            var (danhSach, tong) = await repo.TimKiemAsync(loai, dk);
            return new KetQuaPhanTrang<DoiTacChiTiet>
            {
                DuLieu = danhSach.Select(ChuyenChiTiet).ToList(),
                Trang = dk.Trang,
                SoDong = dk.SoDong,
                TongSoBanGhi = tong
            };
        }

        public async Task<DoiTacChiTiet> LayTheoIdAsync(LoaiDoiTac loai, int id)
            => ChuyenChiTiet(await LayHoacBao404Async(loai, id));

        // ---------- Thêm ----------

        public async Task<DoiTacChiTiet> ThemAsync(LoaiDoiTac loai, LuuDoiTacRequest yc)
        {
            await KiemTraAsync(loai, yc, null);

            var dt = TaoTuYeuCau(yc);
            dt.NguoiTao = IdNguoiDung();
            var idMoi = await repo.ThemAsync(loai, dt);

            // VaiTro là DAI_LY hoặc SIEU_THI → THEM_DAI_LY, THEM_SIEU_THI
            await nhatKy.GhiAsync("THEM_" + loai.VaiTro, loai.Bang, idMoi.ToString(), null, AnhChup(dt));
            return ChuyenChiTiet(await LayHoacBao404Async(loai, idMoi));   // đọc lại để có mã
        }

        // ---------- Sửa ----------

        public async Task CapNhatAsync(LoaiDoiTac loai, int id, LuuDoiTacRequest yc)
        {
            var cu = await LayHoacBao404Async(loai, id);
            await KiemTraAsync(loai, yc, cu);

            var moi = TaoTuYeuCau(yc);
            moi.Id = id;
            moi.NguoiCapNhat = IdNguoiDung();
            await repo.CapNhatAsync(loai, moi);

            await nhatKy.GhiAsync("SUA_" + loai.VaiTro, loai.Bang, id.ToString(), AnhChup(cu), AnhChup(moi));
        }

        // ---------- Xoá mềm ----------

        public async Task XoaAsync(LoaiDoiTac loai, int id)
        {
            var dt = await LayHoacBao404Async(loai, id);

            if (await repo.DangDuocDungAsync(loai, id))
                throw new NghiepVuException(409, loai == LoaiDoiTac.DaiLy
                    ? "Đại lý đang có kho, không thể xoá"
                    : "Siêu thị đã có chuyến hàng, không thể xoá");

            await repo.XoaMemAsync(loai, id, IdNguoiDung());
            await nhatKy.GhiAsync("XOA_" + loai.VaiTro, loai.Bang, id.ToString(), AnhChup(dt), null);
        }

        // ---------- Hàm phụ ----------

        // cu = null là thêm mới, có giá trị là đang sửa
        private async Task KiemTraAsync(LoaiDoiTac loai, LuuDoiTacRequest yc, DoiTac? cu)
        {
            if (await repo.TenDaTonTaiAsync(loai, yc.Ten.Trim(), cu?.Id))
                throw new NghiepVuException(409, $"Đã có {loai.Ten} tên \"{yc.Ten.Trim()}\"");

            // Không chọn tài khoản, hoặc giữ nguyên tài khoản cũ thì không cần kiểm tra tiếp
            if (yc.TaiKhoanQuanLyId is null || yc.TaiKhoanQuanLyId == cu?.TaiKhoanQuanLyId) return;

            var tk = await taiKhoanRepo.LayTheoIdAsync(yc.TaiKhoanQuanLyId.Value)
                ?? throw new NghiepVuException(400, "Không tìm thấy tài khoản quản lý");
            if (tk.MaVaiTro != loai.VaiTro)
                throw new NghiepVuException(400, $"Tài khoản quản lý phải có vai trò {loai.Ten}");
            if (tk.BiKhoa)
                throw new NghiepVuException(400, "Tài khoản quản lý đang bị khoá");
            if (await repo.TaiKhoanDaDuocGanAsync(loai, tk.Id, cu?.Id))
                throw new NghiepVuException(409, $"Tài khoản này đã quản lý {loai.Ten} khác");
        }

        private int IdNguoiDung() => nguoiDung.Id
            ?? throw new NghiepVuException(401, "Chưa đăng nhập");

        private async Task<DoiTac> LayHoacBao404Async(LoaiDoiTac loai, int id)
            => await repo.LayTheoIdAsync(loai, id)
               ?? throw new NghiepVuException(404, $"Không tìm thấy {loai.Ten}");

        private static DoiTac TaoTuYeuCau(LuuDoiTacRequest yc) => new()
        {
            Ten = yc.Ten.Trim(),
            TaiKhoanQuanLyId = yc.TaiKhoanQuanLyId,
            DiaChi = yc.DiaChi.Trim(),
            SoDienThoai = yc.SoDienThoai.Trim(),
            NguoiLienHe = string.IsNullOrWhiteSpace(yc.NguoiLienHe) ? null : yc.NguoiLienHe.Trim()
        };

        // Những trường đưa vào nhật ký
        private static object AnhChup(DoiTac dt) => new
        {
            dt.Ten,
            dt.TaiKhoanQuanLyId,
            dt.DiaChi,
            dt.SoDienThoai,
            dt.NguoiLienHe
        };

        private static DoiTacChiTiet ChuyenChiTiet(DoiTac dt) => new()
        {
            Id = dt.Id,
            Ma = dt.Ma,
            Ten = dt.Ten,
            TaiKhoanQuanLyId = dt.TaiKhoanQuanLyId,
            TenTaiKhoan = dt.TenTaiKhoan,
            EmailTaiKhoan = dt.EmailTaiKhoan,
            DiaChi = dt.DiaChi,
            SoDienThoai = dt.SoDienThoai,
            NguoiLienHe = dt.NguoiLienHe,
            NgayTao = dt.NgayTao
        };
    }
}