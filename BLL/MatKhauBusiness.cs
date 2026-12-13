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

            // 32 byte ngẫu nhiên → 64 ký tự hex, dán vào URL không bị lỗi ký tự đặc biệt
            var ma = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            await maRepo.LuuAsync(tokenService.BamToken(ma), taiKhoan.Id,
                                  TimeSpan.FromMinutes(cauHinh.ThoiHanPhut));

            var duongDan = $"{cauHinh.DuongDanWeb}?token={ma}";
            var noiDung = $@"
<p>Xin chào {WebUtility.HtmlEncode(taiKhoan.HoTen)},</p>
<p>Bạn vừa yêu cầu đặt lại mật khẩu cho tài khoản <b>{taiKhoan.Email}</b>.</p>
<p><a href=""{duongDan}"">Bấm vào đây để đặt mật khẩu mới</a></p>
<p>Hoặc dùng mã: <code>{ma}</code></p>
<p>Mã có hiệu lực trong {cauHinh.ThoiHanPhut} phút và chỉ dùng được một lần.
Nếu bạn không yêu cầu, hãy bỏ qua email này.</p>";

            await emailService.GuiAsync(taiKhoan.Email, "[Agri Supply Chain] Đặt lại mật khẩu", noiDung);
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