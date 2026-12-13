using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Model;

namespace API.Controllers
{
    [ApiController]
    [Route("api/xac-thuc")]
    public class XacThucController(IXacThucBusiness business) : ControllerBase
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

        private int LayIdNguoiDung() => int.Parse(User.FindFirst("sub")!.Value);
    }
}