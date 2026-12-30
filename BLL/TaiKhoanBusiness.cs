using BLL.Interfaces;
using DAL;
using Model;

namespace BLL
{
    public class TaiKhoanBusiness(
        ITaiKhoanRepository taiKhoanRepo,
        ITokenLamMoiRepository tokenRepo,
        IMatKhauBusiness matKhauBusiness,
        INhatKyBusiness nhatKy,
        INguoiDungHienTai nguoiDung) : ITaiKhoanBusiness
    {
        private const string TenBang = "TaiKhoan";

        public async Task<KetQuaPhanTrang<TaiKhoanChiTiet>> TimKiemAsync(TimKiemTaiKhoanRequest dk)
        {
            var (danhSach, tong) = await taiKhoanRepo.TimKiemAsync(dk);
            return new KetQuaPhanTrang<TaiKhoanChiTiet>
            {
                DuLieu = danhSach.Select(ChuyenChiTiet).ToList(),
                Trang = dk.Trang,
                SoDong = dk.SoDong,
                TongSoBanGhi = tong
            };
        }

        public async Task<TaiKhoanChiTiet> LayTheoIdAsync(int id)
            => ChuyenChiTiet(await LayHoacBao404Async(id));

        public async Task<TaiKhoanChiTiet> TaoAsync(TaoTaiKhoanRequest yeuCau)
        {
            var email = yeuCau.Email.Trim().ToLowerInvariant();
            if (await taiKhoanRepo.EmailDaTonTaiAsync(email))
                throw new NghiepVuException(409, "Email đã được sử dụng");

            var maVaiTro = yeuCau.VaiTro.Trim().ToUpperInvariant();
            var taiKhoan = new TaiKhoan
            {
                Email = email,
                MatKhauBam = null,                         // người dùng tự đặt qua email
                HoTen = yeuCau.HoTen.Trim(),
                SoDienThoai = yeuCau.SoDienThoai?.Trim(),
                VaiTroId = VaiTroHeThong.LayId[maVaiTro],
                MaVaiTro = maVaiTro,
                NguoiTao = IdAdmin(),
                NgayTao = DateTime.UtcNow
            };
            taiKhoan.Id = await taiKhoanRepo.ThemAsync(taiKhoan);

            await nhatKy.GhiAsync("TAO_TAI_KHOAN", TenBang, taiKhoan.Id.ToString(), null,
                new { taiKhoan.Email, taiKhoan.HoTen, VaiTro = maVaiTro });

            await matKhauBusiness.GuiMaDatMatKhauAsync(taiKhoan, laTaiKhoanMoi: true);
            return ChuyenChiTiet(taiKhoan);
        }

        public async Task KhoaAsync(int id)
        {
            if (id == IdAdmin())
                throw new NghiepVuException(400, "Không thể tự khoá tài khoản của chính mình");

            var taiKhoan = await LayHoacBao404Async(id);
            if (taiKhoan.BiKhoa) return;                   // đã khoá rồi thì thôi

            await taiKhoanRepo.CapNhatKhoaAsync(id, true, IdAdmin());
            await tokenRepo.ThuHoiTatCaAsync(id);          // đá mọi phiên đăng nhập
            await nhatKy.GhiAsync("KHOA_TAI_KHOAN", TenBang, id.ToString(),
                new { BiKhoa = false }, new { BiKhoa = true });
        }

        public async Task MoKhoaAsync(int id)
        {
            var taiKhoan = await LayHoacBao404Async(id);
            if (!taiKhoan.BiKhoa) return;

            await taiKhoanRepo.CapNhatKhoaAsync(id, false, IdAdmin());
            await nhatKy.GhiAsync("MO_KHOA_TAI_KHOAN", TenBang, id.ToString(),
                new { BiKhoa = true }, new { BiKhoa = false });
        }

        public async Task DoiVaiTroAsync(int id, DoiVaiTroRequest yeuCau)
        {
            if (id == IdAdmin())
                throw new NghiepVuException(400, "Không thể tự đổi vai trò của chính mình");

            var taiKhoan = await LayHoacBao404Async(id);
            var vaiTroMoi = yeuCau.VaiTro.Trim().ToUpperInvariant();
            if (taiKhoan.MaVaiTro == vaiTroMoi) return;
            if (await taiKhoanRepo.DangDuocGanAsync(id))
                throw new NghiepVuException(409,
                    "Tài khoản đang quản lý trang trại, đại lý hoặc siêu thị nên không đổi được vai trò");
            await taiKhoanRepo.CapNhatVaiTroAsync(id, VaiTroHeThong.LayId[vaiTroMoi], IdAdmin());
            await tokenRepo.ThuHoiTatCaAsync(id);          // token cũ còn vai trò cũ → bắt đăng nhập lại
            await nhatKy.GhiAsync("DOI_VAI_TRO", TenBang, id.ToString(),
                new { VaiTro = taiKhoan.MaVaiTro }, new { VaiTro = vaiTroMoi });
        }

        // ---------- Hàm phụ ----------

        private int IdAdmin() => nguoiDung.Id
            ?? throw new NghiepVuException(401, "Chưa đăng nhập");

        private async Task<TaiKhoan> LayHoacBao404Async(int id)
            => await taiKhoanRepo.LayTheoIdAsync(id)
               ?? throw new NghiepVuException(404, "Không tìm thấy tài khoản");

        private static TaiKhoanChiTiet ChuyenChiTiet(TaiKhoan t) => new()
        {
            Id = t.Id,
            Email = t.Email,
            HoTen = t.HoTen,
            SoDienThoai = t.SoDienThoai,
            VaiTro = t.MaVaiTro,
            BiKhoa = t.BiKhoa,
            DaDatMatKhau = t.MatKhauBam is not null,
            LanDangNhapCuoi = t.LanDangNhapCuoi,
            NgayTao = t.NgayTao
        };
    }
}