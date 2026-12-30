using BLL.Interfaces;
using DAL;
using Model;
using System.Text.Json;

namespace BLL
{
    public class XacThucBusiness(
        ITaiKhoanRepository taiKhoanRepo,
        ITokenLamMoiRepository tokenRepo,
        ITokenService tokenService,
        CauHinhJwt cauHinh,
        INhatKyRepository nhatKyRepo,
        INguoiDungHienTai nguoiDung) : IXacThucBusiness
    {
        private const byte VaiTroAdmin = 1;
        private const byte VaiTroNongDan = 2;
        private const string LoiDangNhap = "Email hoặc mật khẩu không đúng";
        private const string LoiPhienHetHan = "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại";

        public async Task<ThongTinTaiKhoan> DangKyAsync(DangKyRequest yeuCau)
        {
            var email = ChuanHoaEmail(yeuCau.Email);
            if (await taiKhoanRepo.EmailDaTonTaiAsync(email))
                throw new NghiepVuException(409, "Email đã được sử dụng");

            var taiKhoan = new TaiKhoan
            {
                Email = email,
                MatKhauBam = BCrypt.Net.BCrypt.HashPassword(yeuCau.MatKhau),
                HoTen = yeuCau.HoTen.Trim(),
                SoDienThoai = yeuCau.SoDienThoai?.Trim(),
                VaiTroId = VaiTroNongDan,
                MaVaiTro = "NONG_DAN"
            };
            taiKhoan.Id = await taiKhoanRepo.ThemAsync(taiKhoan);

            await nhatKyRepo.GhiAsync(new NhatKyHeThong
            {
                TaiKhoanId = taiKhoan.Id,
                HanhDong = "DANG_KY",
                TenBang = "TaiKhoan",
                IdBanGhi = taiKhoan.Id.ToString(),
                GiaTriMoi = JsonSerializer.Serialize(new { taiKhoan.Email, taiKhoan.HoTen, VaiTro = taiKhoan.MaVaiTro }),
                DiaChiIP = nguoiDung.DiaChiIP
            });

            return ChuyenThongTin(taiKhoan);
        }

        public async Task<KetQuaDangNhap> DangNhapAsync(DangNhapRequest yeuCau)
        {
            var taiKhoan = await taiKhoanRepo.LayTheoEmailAsync(ChuanHoaEmail(yeuCau.Email));

            if (taiKhoan is null || taiKhoan.MatKhauBam is null
                || !BCrypt.Net.BCrypt.Verify(yeuCau.MatKhau, taiKhoan.MatKhauBam))
                throw new NghiepVuException(401, LoiDangNhap);

            if (taiKhoan.BiKhoa)
                throw new NghiepVuException(403, "Tài khoản đã bị khoá, liên hệ quản trị viên");

            await taiKhoanRepo.CapNhatLanDangNhapAsync(taiKhoan.Id, DateTime.UtcNow);

            var refreshToken = tokenService.TaoRefreshToken();
            var banGhiToken = TaoBanGhiToken(taiKhoan.Id, refreshToken);
            await tokenRepo.ThemAsync(banGhiToken);

            await nhatKyRepo.GhiAsync(new NhatKyHeThong
            {
                TaiKhoanId = taiKhoan.Id,
                HanhDong = "DANG_NHAP",
                TenBang = "TaiKhoan",
                IdBanGhi = taiKhoan.Id.ToString(),
                DiaChiIP = nguoiDung.DiaChiIP
            });

            return TaoKetQua(taiKhoan, refreshToken, banGhiToken.HetHanLuc);
        }

        public async Task<KetQuaDangNhap> LamMoiTokenAsync(string refreshToken)
        {
            var tokenCu = await tokenRepo.LayTheoBamAsync(tokenService.BamToken(refreshToken))
                          ?? throw new NghiepVuException(401, LoiPhienHetHan);

            if (tokenCu.ThuHoiLuc is not null)
            {
                await tokenRepo.ThuHoiTatCaAsync(tokenCu.TaiKhoanId);
                throw new NghiepVuException(401, LoiPhienHetHan);
            }

            if (tokenCu.HetHanLuc <= DateTime.UtcNow)
                throw new NghiepVuException(401, LoiPhienHetHan);

            var taiKhoan = await taiKhoanRepo.LayTheoIdAsync(tokenCu.TaiKhoanId);
            if (taiKhoan is null || taiKhoan.BiKhoa)
            {
                await tokenRepo.ThuHoiTatCaAsync(tokenCu.TaiKhoanId);
                throw new NghiepVuException(401, LoiPhienHetHan);
            }

            var refreshTokenMoi = tokenService.TaoRefreshToken();
            var banGhiMoi = TaoBanGhiToken(taiKhoan.Id, refreshTokenMoi);
            if (!await tokenRepo.DoiTokenAsync(tokenCu.Id, banGhiMoi))
                throw new NghiepVuException(401, LoiPhienHetHan);

            return TaoKetQua(taiKhoan, refreshTokenMoi, banGhiMoi.HetHanLuc);
        }

        public async Task DangXuatAsync(int taiKhoanId, string refreshToken)
        {
            var token = await tokenRepo.LayTheoBamAsync(tokenService.BamToken(refreshToken));
            if (token is not null && token.TaiKhoanId == taiKhoanId && token.ThuHoiLuc is null)
                await tokenRepo.ThuHoiAsync(token.Id);
        }

        public async Task TaoAdminMacDinhAsync(string email, string matKhau, string hoTen)
        {
            if (await taiKhoanRepo.CoTaiKhoanVaiTroAsync(VaiTroAdmin)) return;

            await taiKhoanRepo.ThemAsync(new TaiKhoan
            {
                Email = ChuanHoaEmail(email),
                MatKhauBam = BCrypt.Net.BCrypt.HashPassword(matKhau),
                HoTen = hoTen,
                VaiTroId = VaiTroAdmin
            });
        }

        private TokenLamMoi TaoBanGhiToken(int taiKhoanId, string refreshToken) => new()
        {
            TaiKhoanId = taiKhoanId,
            TokenBam = tokenService.BamToken(refreshToken),
            HetHanLuc = DateTime.UtcNow.AddDays(cauHinh.RefreshTokenNgay)
        };

        private KetQuaDangNhap TaoKetQua(TaiKhoan taiKhoan, string refreshToken, DateTime refreshHetHan)
        {
            var (accessToken, accessHetHan) = tokenService.TaoAccessToken(taiKhoan);
            return new KetQuaDangNhap
            {
                AccessToken = accessToken,
                AccessTokenHetHan = accessHetHan,
                RefreshToken = refreshToken,
                RefreshTokenHetHan = refreshHetHan,
                TaiKhoan = ChuyenThongTin(taiKhoan)
            };
        }

        private static ThongTinTaiKhoan ChuyenThongTin(TaiKhoan t) => new()
        {
            Id = t.Id,
            Email = t.Email,
            HoTen = t.HoTen,
            VaiTro = t.MaVaiTro
        };

        private static string ChuanHoaEmail(string email) => email.Trim().ToLowerInvariant();
    }
}