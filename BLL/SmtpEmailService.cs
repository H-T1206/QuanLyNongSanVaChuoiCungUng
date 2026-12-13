using BLL.Interfaces;
using Model;
using System.Net.Mail;

namespace BLL
{
    public class SmtpEmailService(CauHinhEmail cauHinh) : IEmailService
    {
        public async Task GuiAsync(string nguoiNhan, string tieuDe, string noiDungHtml)
        {
            using var thu = new MailMessage
            {
                From = new MailAddress(cauHinh.NguoiGui, cauHinh.TenNguoiGui),
                Subject = tieuDe,
                Body = noiDungHtml,
                IsBodyHtml = true
            };
            thu.To.Add(nguoiNhan);

            using var smtp = new SmtpClient(cauHinh.SmtpHost, cauHinh.SmtpPort) { EnableSsl = false };
            await smtp.SendMailAsync(thu);
        }
    }
}