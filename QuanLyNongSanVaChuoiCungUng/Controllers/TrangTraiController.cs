using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [ApiController]
    [Route("api/trang-trai")]
    // Tầng 1: chỉ Admin và Nông dân vào được. Tầng 2 (chủ sở hữu) kiểm tra trong BLL
    [Authorize(Roles = VaiTroHeThong.Admin + "," + VaiTroHeThong.NongDan)]
    public class TrangTraiController(ITrangTraiBusiness business) : ControllerBase
    {
        // GET /api/trang-trai?trang=1&soDong=20&tuKhoa=hoa&tinh=Lâm Đồng&chuTrangTraiId=2
        [HttpGet]
        public async Task<IActionResult> TimKiem([FromQuery] TimKiemTrangTraiRequest dieuKien)
            => Ok(await business.TimKiemAsync(dieuKien));

        // GET /api/trang-trai/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> LayTheoId(int id)
            => Ok(await business.LayTheoIdAsync(id));

        // POST /api/trang-trai
        [HttpPost]
        public async Task<IActionResult> Them(LuuTrangTraiRequest yeuCau)
        {
            var trangTrai = await business.ThemAsync(yeuCau);
            return CreatedAtAction(nameof(LayTheoId), new { id = trangTrai.Id }, trangTrai);
        }

        // PUT /api/trang-trai/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> CapNhat(int id, LuuTrangTraiRequest yeuCau)
        {
            await business.CapNhatAsync(id, yeuCau);
            return NoContent();
        }

        // DELETE /api/trang-trai/5   (xoá mềm)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Xoa(int id)
        {
            await business.XoaAsync(id);
            return NoContent();
        }
    }
}