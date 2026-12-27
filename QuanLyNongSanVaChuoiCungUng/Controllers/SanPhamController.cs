using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [ApiController]
    [Route("api/san-pham")]
    [Authorize]                                   // mọi API đều phải đăng nhập
    public class SanPhamController(ISanPhamBusiness business) : ControllerBase
    {
        // ---------- Đọc: mọi vai trò ----------

        [HttpGet]
        public async Task<IActionResult> TimKiem([FromQuery] TimKiemSanPhamRequest dieuKien)
            => Ok(await business.TimKiemAsync(dieuKien));

        [HttpGet("tat-ca")]
        public async Task<IActionResult> TatCa()
            => Ok(await business.LayTatCaAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> LayTheoId(int id)
            => Ok(await business.LayTheoIdAsync(id));

        // ---------- Ghi: chỉ Admin ----------

        [HttpPost]
        [Authorize(Roles = VaiTroHeThong.Admin)]
        public async Task<IActionResult> Them(LuuSanPhamRequest yeuCau)
        {
            var sanPham = await business.ThemAsync(yeuCau);
            return CreatedAtAction(nameof(LayTheoId), new { id = sanPham.Id }, sanPham);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = VaiTroHeThong.Admin)]
        public async Task<IActionResult> CapNhat(int id, LuuSanPhamRequest yeuCau)
        {
            await business.CapNhatAsync(id, yeuCau);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = VaiTroHeThong.Admin)]
        public async Task<IActionResult> Xoa(int id)
        {
            await business.XoaAsync(id);
            return NoContent();
        }
    }
}