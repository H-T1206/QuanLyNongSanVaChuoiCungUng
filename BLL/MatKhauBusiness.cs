using BLL.Interfaces;
using DAL;
using Model;
using System.Net;
using System.Security.Cryptography;

namespace BLL
{
    public class MatKhauBusiness(
        ITaiKhoanRepository taiKhoanRepo,
        ITokenLamMoiRepository tokenRepo,
        IMaDatLaiMatKhauRepository maRepo,
        ITokenService tokenService,
        IEmailService emailService,
        CauHinhDatLaiMatKhau cauHinh) : IMatKhauBusiness
    {
        private const string LoiMaKhongHopLe = "Mã đặt lại mật khẩu không hợp lệ hoặc đã hết hạn";

        public async Task QuenMatKhauAsync(QuenMatKhauRequest yeuCau)
        {
            var taiKhoan = await taiKhoanRepo.LayTheoEmailAsync(yeuCau.Email.Trim().ToLowerInvariant());

            // Không tồn tại hoặc bị khoá: dừng im lặng, không báo lỗi để tránh dò email
            if (taiKhoan is null || taiKhoan.BiKhoa) return;

            await GuiMaDatMatKhauAsync(taiKhoan, laTaiKhoanMoi: false);
        }

        public async Task GuiMaDatMatKhauAsync(TaiKhoan taiKhoan, bool laTaiKhoanMoi)
        {
            // 32 byte ngẫu nhiên → 64 ký tự hex, dán vào URL không bị lỗi ký tự đặc biệt
            var ma = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            await maRepo.LuuAsync(tokenService.BamToken(ma), taiKhoan.Id,
                                  TimeSpan.FromMinutes(cauHinh.ThoiHanPhut));

            var tieuDe = laTaiKhoanMoi
                ? "[Agri Supply Chain] Kích hoạt tài khoản"
                : "[Agri Supply Chain] Đặt lại mật khẩu";
            var loiMo = laTaiKhoanMoi
                ? $"Quản trị viên đã tạo tài khoản <b>{taiKhoan.Email}</b> cho bạn trên hệ thống Agri Supply Chain. Hãy đặt mật khẩu để bắt đầu sử dụng."
                : $"Bạn vừa yêu cầu đặt lại mật khẩu cho tài khoản <b>{taiKhoan.Email}</b>.";

            var duongDan = $"{cauHinh.DuongDanWeb}?token={ma}";
            var noiDung = $@"
<p>Xin chào {WebUtility.HtmlEncode(taiKhoan.HoTen)},</p>
<p>{loiMo}</p>
<p><a href=""{duongDan}"">Bấm vào đây để đặt mật khẩu</a></p>
<p>Hoặc dùng mã: <code>{ma}</code></p>
<p>Mã có hiệu lực trong {cauHinh.ThoiHanPhut} phút và chỉ dùng được một lần.
Hết hạn thì dùng chức năng Quên mật khẩu để nhận mã mới.</p>";

            await emailService.GuiAsync(taiKhoan.Email, tieuDe, noiDung);
        }

        public async Task DatLaiMatKhauAsync(DatLaiMatKhauRequest yeuCau)
        {
            // Lấy và xoá mã trong Redis: sai, hết hạn hoặc đã dùng rồi đều trả null
            var taiKhoanId = await maRepo.LayVaXoaAsync(tokenService.BamToken(yeuCau.Token.Trim()))
                             ?? throw new NghiepVuException(400, LoiMaKhongHopLe);

            var taiKhoan = await taiKhoanRepo.LayTheoIdAsync(taiKhoanId)
                           ?? throw new NghiepVuException(400, LoiMaKhongHopLe);

            if (taiKhoan.BiKhoa)
                throw new NghiepVuException(403, "Tài khoản đã bị khoá, liên hệ quản trị viên");

            await taiKhoanRepo.CapNhatMatKhauAsync(taiKhoan.Id, BCrypt.Net.BCrypt.HashPassword(yeuCau.MatKhauMoi));

            // Đổi mật khẩu xong thì mọi thiết bị đang đăng nhập phải đăng nhập lại
            await tokenRepo.ThuHoiTatCaAsync(taiKhoan.Id);
        }
    }
}