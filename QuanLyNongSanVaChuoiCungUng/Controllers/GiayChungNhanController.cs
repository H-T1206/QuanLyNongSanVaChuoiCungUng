using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    // Giấy chứng nhận luôn thuộc về một lô nên địa chỉ nằm dưới lô
    [ApiController]
    [Route("api/lo-nong-san/{loId:int}/giay-chung-nhan")]
    [Authorize]
    public class GiayChungNhanController(IGiayChungNhanBusiness business) : ControllerBase
    {
        // GET /api/lo-nong-san/1/giay-chung-nhan
        [HttpGet]
        public async Task<IActionResult> LayTheoLo(int loId)
            => Ok(await business.LayTheoLoAsync(loId));

        // GET /api/lo-nong-san/1/giay-chung-nhan/3/tep   (mở tệp PDF hoặc ảnh)
        [HttpGet("{id:int}/tep")]
        public async Task<IActionResult> MoTep(int loId, int id)
        {
            var (noiDung, kieuTep) = await business.MoTepAsync(loId, id);
            return File(noiDung, kieuTep);
        }

        // POST /api/lo-nong-san/1/giay-chung-nhan   (form-data, không phải JSON)
        [HttpPost]
        [Authorize(Roles = VaiTroHeThong.NongDan)]
        public async Task<IActionResult> Them(int loId, [FromForm] ThemGiayChungNhanRequest yeuCau, IFormFile? tep)
        {
            if (tep is null || tep.Length == 0)
                return Problem(title: "Vui lòng chọn tệp chứng nhận", statusCode: 400);

            using var noiDung = tep.OpenReadStream();
            var gcn = await business.ThemAsync(loId, yeuCau, noiDung, tep.FileName);
            return StatusCode(StatusCodes.Status201Created, gcn);
        }

        // DELETE /api/lo-nong-san/1/giay-chung-nhan/3   (xoá mềm)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = VaiTroHeThong.NongDan)]
        public async Task<IActionResult> Xoa(int loId, int id)
        {
            await business.XoaAsync(loId, id);
            return NoContent();
        }
    }
}