using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [ApiController]
    [Route("api/lo-nong-san")]
    [Authorize]                                   // cả 4 vai trò đều xem được
    public class LoNongSanController(ILoNongSanBusiness business) : ControllerBase
    {
        // GET /api/lo-nong-san?trangThai=DA_DANG_KY&tuKhoa=LOT-2026
        [HttpGet]
        public async Task<IActionResult> TimKiem([FromQuery] TimKiemLoNongSanRequest dieuKien)
            => Ok(await business.TimKiemAsync(dieuKien));

        // GET /api/lo-nong-san/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> LayTheoId(int id)
            => Ok(await business.LayTheoIdAsync(id));

        // GET /api/lo-nong-san/5/hanh-trinh
        [HttpGet("{id:int}/hanh-trinh")]
        public async Task<IActionResult> LayHanhTrinh(int id)
            => Ok(await business.LayHanhTrinhAsync(id));

        // POST /api/lo-nong-san
        [HttpPost]
        [Authorize(Roles = VaiTroHeThong.NongDan)]   // chỉ nông dân đăng ký và sửa lô
        public async Task<IActionResult> DangKy(LuuLoNongSanRequest yeuCau)
        {
            var lo = await business.DangKyAsync(yeuCau);
            return CreatedAtAction(nameof(LayTheoId), new { id = lo.Id }, lo);
        }

        // PUT /api/lo-nong-san/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = VaiTroHeThong.NongDan)]
        public async Task<IActionResult> CapNhat(int id, LuuLoNongSanRequest yeuCau)
        {
            await business.CapNhatAsync(id, yeuCau);
            return NoContent();
        }
    }
}