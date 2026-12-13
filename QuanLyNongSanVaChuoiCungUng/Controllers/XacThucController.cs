using BLL;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Model;

namespace API.Controllers
{
    [ApiController]
    [Route("api/xac-thuc")]
    public class XacThucController(IXacThucBusiness business, IMatKhauBusiness matKhauBusiness) : ControllerBase
    {
        [HttpPost("dang-ky")]
        public async Task<IActionResult> DangKy(DangKyRequest yeuCau)
        {
            var taiKhoan = await business.DangKyAsync(yeuCau);
            return StatusCode(StatusCodes.Status201Created, taiKhoan);
        }

        [HttpPost("dang-nhap")]
        [EnableRateLimiting("dang-nhap")]
        public async Task<IActionResult> DangNhap(DangNhapRequest yeuCau)
            => Ok(await business.DangNhapAsync(yeuCau));

        [HttpPost("lam-moi-token")]
        public async Task<IActionResult> LamMoiToken(LamMoiTokenRequest yeuCau)
            => Ok(await business.LamMoiTokenAsync(yeuCau.RefreshToken));

        [Authorize]
        [HttpPost("dang-xuat")]
        public async Task<IActionResult> DangXuat(LamMoiTokenRequest yeuCau)
        {
            await business.DangXuatAsync(LayIdNguoiDung(), yeuCau.RefreshToken);
            return NoContent();
        }

        [Authorize]
        [HttpGet("toi")]
        public IActionResult ThongTinCuaToi() => Ok(new ThongTinTaiKhoan
        {
            Id = LayIdNguoiDung(),
            Email = User.FindFirst("email")?.Value ?? "",
            HoTen = User.FindFirst("name")?.Value ?? "",
            VaiTro = User.FindFirst("role")?.Value ?? ""
        });

        // ---------- 3.2 Quên mật khẩu ----------
        [HttpPost("quen-mat-khau")]
        [EnableRateLimiting("dang-nhap")]   // chống spam email: tối đa 5 lần/phút/IP
        public async Task<IActionResult> QuenMatKhau(QuenMatKhauRequest yeuCau)
        {
            await matKhauBusiness.QuenMatKhauAsync(yeuCau);
            return Ok(new { thongBao = "Nếu email đã đăng ký, hướng dẫn đặt lại mật khẩu đã được gửi tới hộp thư" });
        }

        [HttpPost("dat-lai-mat-khau")]
        public async Task<IActionResult> DatLaiMatKhau(DatLaiMatKhauRequest yeuCau)
        {
            await matKhauBusiness.DatLaiMatKhauAsync(yeuCau);
            return NoContent();
        }

        private int LayIdNguoiDung() => int.Parse(User.FindFirst("sub")!.Value);
    }
}