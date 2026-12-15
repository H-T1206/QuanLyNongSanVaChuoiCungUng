using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Models;
using Web.Services;

namespace Web.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class NhatKyController(ApiClient api) : Controller
    {
        private const int SoDongMoiTrang = 20;

        [HttpGet]
        public async Task<IActionResult> Index(TimKiemNhatKyViewModel dieuKien)
        {
            if (dieuKien.Trang < 1) dieuKien.Trang = 1;

            var duongDan = $"api/nhat-ky?trang={dieuKien.Trang}&soDong={SoDongMoiTrang}";
            if (!string.IsNullOrWhiteSpace(dieuKien.TenBang))
                duongDan += "&tenBang=" + Uri.EscapeDataString(dieuKien.TenBang);
            if (!string.IsNullOrWhiteSpace(dieuKien.IdBanGhi))
                duongDan += "&idBanGhi=" + Uri.EscapeDataString(dieuKien.IdBanGhi.Trim());

            var kq = await api.GetAsync<KetQuaPhanTrang<NhatKyDong>>(duongDan);
            if (kq.MaTrangThai == 401)
                return RedirectToAction("DangNhap", "XacThuc", new { returnUrl = Request.Path + Request.QueryString });
            if (!kq.ThanhCong) ViewData["Loi"] = kq.ThongBao;

            return View(new DanhSachNhatKyViewModel
            {
                DieuKien = dieuKien,
                KetQua = kq.DuLieu ?? new KetQuaPhanTrang<NhatKyDong>()
            });
        }
    }
}