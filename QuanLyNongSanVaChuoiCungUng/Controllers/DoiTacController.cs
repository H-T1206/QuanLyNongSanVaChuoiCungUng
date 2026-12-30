using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    // Lớp cha: 5 API dùng chung cho đại lý và siêu thị
    [ApiController]
    [Authorize(Roles = VaiTroHeThong.Admin)]
    public abstract class DoiTacController(IDoiTacBusiness business, LoaiDoiTac loai) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> TimKiem([FromQuery] TimKiemDoiTacRequest dieuKien)
            => Ok(await business.TimKiemAsync(loai, dieuKien));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> LayTheoId(int id)
            => Ok(await business.LayTheoIdAsync(loai, id));

        [HttpPost]
        public async Task<IActionResult> Them(LuuDoiTacRequest yeuCau)
        {
            var doiTac = await business.ThemAsync(loai, yeuCau);
            return CreatedAtAction(nameof(LayTheoId), new { id = doiTac.Id }, doiTac);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> CapNhat(int id, LuuDoiTacRequest yeuCau)
        {
            await business.CapNhatAsync(loai, id, yeuCau);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Xoa(int id)
        {
            await business.XoaAsync(loai, id);
            return NoContent();
        }
    }

    // Hai lớp con: chỉ khác địa chỉ và loại đối tác
    [Route("api/dai-ly")]
    public class DaiLyController(IDoiTacBusiness business) : DoiTacController(business, LoaiDoiTac.DaiLy);

    [Route("api/sieu-thi")]
    public class SieuThiController(IDoiTacBusiness business) : DoiTacController(business, LoaiDoiTac.SieuThi);
}