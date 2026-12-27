using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Models;
using Web.Services;

namespace Web.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class QuanLySanPhamController(ApiClient api) : Controller
    {
        private const int SoDongMoiTrang = 10;

        // ---------- Danh sách + tìm kiếm + phân trang ----------

        [HttpGet]
        public async Task<IActionResult> Index(TimKiemSanPhamViewModel dieuKien)
        {
            if (dieuKien.Trang < 1) dieuKien.Trang = 1;

            var duongDan = $"api/san-pham?trang={dieuKien.Trang}&soDong={SoDongMoiTrang}";
            if (!string.IsNullOrWhiteSpace(dieuKien.TuKhoa))
                duongDan += "&tuKhoa=" + Uri.EscapeDataString(dieuKien.TuKhoa.Trim());
            if (!string.IsNullOrWhiteSpace(dieuKien.Nhom))
                duongDan += "&nhom=" + Uri.EscapeDataString(dieuKien.Nhom);

            var kq = await api.GetAsync<KetQuaPhanTrang<SanPhamChiTiet>>(duongDan);
            if (kq.MaTrangThai == 401) return ChuyenDangNhap();
            if (!kq.ThanhCong) ViewData["Loi"] = kq.ThongBao;

            return View(new DanhSachSanPhamViewModel
            {
                DieuKien = dieuKien,
                KetQua = kq.DuLieu ?? new KetQuaPhanTrang<SanPhamChiTiet>()
            });
        }

        // ---------- Thêm ----------

        [HttpGet]
        public IActionResult Tao() => View("Luu", new LuuSanPhamViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tao(LuuSanPhamViewModel vm)
        {
            if (!ModelState.IsValid) return View("Luu", vm);

            var kq = await api.PostAsync<SanPhamChiTiet>("api/san-pham", DuLieuGui(vm));
            if (kq.MaTrangThai == 401) return ChuyenDangNhap();
            if (!kq.ThanhCong)
            {
                GanLoi(kq);
                return View("Luu", vm);
            }

            TempData["ThongBao"] = $"Đã thêm sản phẩm {kq.DuLieu?.Ma} – {vm.Ten.Trim()}.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- Sửa ----------

        [HttpGet]
        public async Task<IActionResult> Sua(int id)
        {
            var kq = await api.GetAsync<SanPhamChiTiet>($"api/san-pham/{id}");
            if (kq.MaTrangThai == 401) return ChuyenDangNhap();
            if (!kq.ThanhCong || kq.DuLieu is null)
            {
                TempData["Loi"] = kq.ThongBao ?? "Không tìm thấy sản phẩm";
                return RedirectToAction(nameof(Index));
            }

            var sp = kq.DuLieu;
            return View("Luu", new LuuSanPhamViewModel
            {
                Id = sp.Id,
                Ma = sp.Ma,
                Ten = sp.Ten,
                NhomSanPham = sp.NhomSanPham,
                DonViTinh = sp.DonViTinh,
                SoNgayBaoQuan = sp.SoNgayBaoQuan
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sua(int id, LuuSanPhamViewModel vm)
        {
            vm.Id = id;
            if (!ModelState.IsValid) return View("Luu", vm);

            var kq = await api.PutAsync<object>($"api/san-pham/{id}", DuLieuGui(vm));
            if (kq.MaTrangThai == 401) return ChuyenDangNhap();
            if (!kq.ThanhCong)
            {
                GanLoi(kq);
                return View("Luu", vm);
            }

            TempData["ThongBao"] = $"Đã cập nhật sản phẩm {vm.Ma}.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- Xoá (xoá mềm ở API) ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id, string? ma, string? quayLai)
        {
            var kq = await api.DeleteAsync<object>($"api/san-pham/{id}");
            if (kq.MaTrangThai == 401) return ChuyenDangNhap();

            if (kq.ThanhCong) TempData["ThongBao"] = $"Đã xoá sản phẩm {ma}.";
            else TempData["Loi"] = kq.ThongBao;

            return !string.IsNullOrEmpty(quayLai) && Url.IsLocalUrl(quayLai)
                ? LocalRedirect(quayLai)
                : RedirectToAction(nameof(Index));
        }

        // ---------- Hàm phụ ----------

        private static object DuLieuGui(LuuSanPhamViewModel vm) => new
        {
            ten = vm.Ten,
            nhomSanPham = vm.NhomSanPham,
            donViTinh = vm.DonViTinh,
            soNgayBaoQuan = vm.SoNgayBaoQuan
        };

        // Đưa lỗi API về đúng ô trên form
        private void GanLoi<T>(KetQuaApi<T> kq)
        {
            if (kq.MaTrangThai == 409)          // trùng tên → báo ngay dưới ô Tên
            {
                ModelState.AddModelError(nameof(LuuSanPhamViewModel.Ten), kq.ThongBao ?? "Tên sản phẩm đã tồn tại");
                return;
            }
            if (kq.LoiTheoTruong.Count == 0)
                ModelState.AddModelError("", kq.ThongBao ?? "Không lưu được sản phẩm");
            foreach (var (truong, dsLoi) in kq.LoiTheoTruong)
                foreach (var loi in dsLoi) ModelState.AddModelError(truong, loi);
        }

        private IActionResult ChuyenDangNhap()
            => RedirectToAction("DangNhap", "XacThuc", new { returnUrl = Request.Path + Request.QueryString });
    }
}