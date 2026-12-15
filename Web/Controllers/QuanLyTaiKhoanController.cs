using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Models;
using Web.Services;

namespace Web.Controllers
{
    [Authorize(Roles = "ADMIN")]   // lớp bảo vệ thứ 2: không phải Admin → trang "Không có quyền"
    public class QuanLyTaiKhoanController(ApiClient api) : Controller
    {
        private const int SoDongMoiTrang = 10;

        // ---------- Danh sách + tìm kiếm + phân trang ----------

        [HttpGet]
        public async Task<IActionResult> Index(TimKiemTaiKhoanViewModel dieuKien)
        {
            if (dieuKien.Trang < 1) dieuKien.Trang = 1;

            var duongDan = $"api/tai-khoan?trang={dieuKien.Trang}&soDong={SoDongMoiTrang}";
            if (!string.IsNullOrWhiteSpace(dieuKien.TuKhoa))
                duongDan += "&tuKhoa=" + Uri.EscapeDataString(dieuKien.TuKhoa.Trim());
            if (!string.IsNullOrWhiteSpace(dieuKien.VaiTro))
                duongDan += "&vaiTro=" + dieuKien.VaiTro;
            if (dieuKien.BiKhoa is not null)
                duongDan += "&biKhoa=" + (dieuKien.BiKhoa.Value ? "true" : "false");

            var kq = await api.GetAsync<KetQuaPhanTrang<TaiKhoanChiTiet>>(duongDan);
            if (kq.MaTrangThai == 401) return ChuyenDangNhap();
            if (!kq.ThanhCong) ViewData["Loi"] = kq.ThongBao;

            return View(new DanhSachTaiKhoanViewModel
            {
                DieuKien = dieuKien,
                KetQua = kq.DuLieu ?? new KetQuaPhanTrang<TaiKhoanChiTiet>()
            });
        }

        // ---------- Tạo tài khoản ----------

        [HttpGet]
        public IActionResult Tao() => View(new TaoTaiKhoanViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tao(TaoTaiKhoanViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = await api.PostAsync<TaiKhoanChiTiet>("api/tai-khoan", new
            {
                email = vm.Email,
                hoTen = vm.HoTen,
                soDienThoai = vm.SoDienThoai,
                vaiTro = vm.VaiTro
            });
            if (kq.MaTrangThai == 401) return ChuyenDangNhap();

            if (!kq.ThanhCong)
            {
                if (kq.LoiTheoTruong.Count == 0)
                    ModelState.AddModelError("", kq.ThongBao ?? "Không tạo được tài khoản");
                foreach (var (truong, dsLoi) in kq.LoiTheoTruong)
                    foreach (var loi in dsLoi) ModelState.AddModelError(truong, loi);
                return View(vm);
            }

            TempData["ThongBao"] = $"Đã tạo tài khoản {vm.Email}. Email kích hoạt đã được gửi tới địa chỉ này.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- Khoá, mở khoá, đổi vai trò ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Khoa(int id, string? quayLai)
            => XuLyAsync(api.PutAsync<object>($"api/tai-khoan/{id}/khoa"), "Đã khoá tài khoản.", quayLai);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> MoKhoa(int id, string? quayLai)
            => XuLyAsync(api.PutAsync<object>($"api/tai-khoan/{id}/mo-khoa"), "Đã mở khoá tài khoản.", quayLai);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> DoiVaiTro(int id, string vaiTro, string? quayLai)
            => XuLyAsync(api.PutAsync<object>($"api/tai-khoan/{id}/vai-tro", new { vaiTro }),
                         $"Đã đổi vai trò thành {VaiTroHienThi.LayTen(vaiTro)}.", quayLai);

        // ---------- Hàm phụ ----------

        private async Task<IActionResult> XuLyAsync(Task<KetQuaApi<object>> thaoTac, string thongBao, string? quayLai)
        {
            var kq = await thaoTac;
            if (kq.MaTrangThai == 401) return ChuyenDangNhap();

            if (kq.ThanhCong) TempData["ThongBao"] = thongBao;
            else TempData["Loi"] = kq.ThongBao;

            // Quay về đúng trang, đúng bộ lọc đang xem
            return !string.IsNullOrEmpty(quayLai) && Url.IsLocalUrl(quayLai)
                ? LocalRedirect(quayLai)
                : RedirectToAction(nameof(Index));
        }

        private IActionResult ChuyenDangNhap()
            => RedirectToAction("DangNhap", "XacThuc", new { returnUrl = Request.Path + Request.QueryString });
    }
}