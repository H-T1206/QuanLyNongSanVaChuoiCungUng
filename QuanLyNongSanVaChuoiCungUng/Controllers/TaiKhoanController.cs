using BLL;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [ApiController]
    [Route("api/tai-khoan")]
    [Authorize(Roles = VaiTroHeThong.Admin)]      // cả controller chỉ Admin dùng được
    public class TaiKhoanController(ITaiKhoanBusiness business) : ControllerBase
    {
        // GET /api/tai-khoan?trang=1&soDong=20&tuKhoa=daily&vaiTro=DAI_LY&biKhoa=false
        [HttpGet]
        public async Task<IActionResult> TimKiem([FromQuery] TimKiemTaiKhoanRequest dieuKien)
            => Ok(await business.TimKiemAsync(dieuKien));

        // GET /api/tai-khoan/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> LayTheoId(int id)
            => Ok(await business.LayTheoIdAsync(id));

        // POST /api/tai-khoan
        [HttpPost]
        public async Task<IActionResult> Tao(TaoTaiKhoanRequest yeuCau)
        {
            var taiKhoan = await business.TaoAsync(yeuCau);
            return CreatedAtAction(nameof(LayTheoId), new { id = taiKhoan.Id }, taiKhoan);
        }

        // PUT /api/tai-khoan/5/khoa
        [HttpPut("{id:int}/khoa")]
        public async Task<IActionResult> Khoa(int id)
        {
            await business.KhoaAsync(id);
            return NoContent();
        }

        // PUT /api/tai-khoan/5/mo-khoa
        [HttpPut("{id:int}/mo-khoa")]
        public async Task<IActionResult> MoKhoa(int id)
        {
            await business.MoKhoaAsync(id);
            return NoContent();
        }

        // PUT /api/tai-khoan/5/vai-tro   body: { "vaiTro": "SIEU_THI" }
        [HttpPut("{id:int}/vai-tro")]
        public async Task<IActionResult> DoiVaiTro(int id, DoiVaiTroRequest yeuCau)
        {
            await business.DoiVaiTroAsync(id, yeuCau);
            return NoContent();
        }
    }
}