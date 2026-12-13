using BLL;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [ApiController]
    [Route("api/nhat-ky")]
    [Authorize(Roles = VaiTroHeThong.Admin)]
    public class NhatKyController(INhatKyBusiness business) : ControllerBase
    {
        // GET /api/nhat-ky?trang=1&soDong=20&tenBang=TaiKhoan&idBanGhi=5
        [HttpGet]
        public async Task<IActionResult> TimKiem([FromQuery] TimKiemNhatKyRequest dieuKien)
            => Ok(await business.TimKiemAsync(dieuKien));
    }
}