using BLL;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/vai-tro")]
    public class VaiTroController(IVaiTroBusiness business) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> LayTatCa() => Ok(await business.LayTatCaAsync());
    }
}