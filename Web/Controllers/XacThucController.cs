using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Models;
using Web.Services;

namespace Web.Controllers
{
    public class XacThucController(ApiClient api) : Controller
    {
        // ---------- Đăng nhập ----------

        [HttpGet]
        public IActionResult DangNhap(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new DangNhapViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(DangNhapViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = await api.PostAsync<KetQuaDangNhap>("api/xac-thuc/dang-nhap",
                new { email = vm.Email, matKhau = vm.MatKhau });

            if (!kq.ThanhCong || kq.DuLieu is null)
            {
                ModelState.AddModelError("", kq.ThongBao ?? "Đăng nhập thất bại");
                return View(vm);
            }

            await GhiCookieDangNhapAsync(kq.DuLieu);

            // Chỉ quay về đường dẫn nội bộ, chống chuyển hướng sang trang lừa đảo
            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return LocalRedirect(vm.ReturnUrl);
            return RedirectToAction("Index", "Home");
        }

        // ---------- Đăng ký (Nông dân) ----------

        [HttpGet]
        public IActionResult DangKy() => View(new DangKyViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(DangKyViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = await api.PostAsync<ThongTinTaiKhoan>("api/xac-thuc/dang-ky", new
            {
                email = vm.Email,
                matKhau = vm.MatKhau,
                hoTen = vm.HoTen,
                soDienThoai = vm.SoDienThoai
            });

            if (!kq.ThanhCong)
            {
                ThemLoiApiVaoForm(kq.ThongBao, kq.LoiTheoTruong);
                return View(vm);
            }

            TempData["ThongBao"] = "Đăng ký thành công. Hãy đăng nhập bằng tài khoản vừa tạo.";
            return RedirectToAction(nameof(DangNhap));
        }

        // ---------- Đăng xuất ----------

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            var refreshToken = await HttpContext.GetTokenAsync("refresh_token");
            if (refreshToken is not null)
                await api.PostAsync<object>("api/xac-thuc/dang-xuat", new { refreshToken });   // thu hồi phía API

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);  // xoá cookie phía Web
            return RedirectToAction(nameof(DangNhap));
        }

        // ---------- Quên mật khẩu ----------

        [HttpGet]
        public IActionResult QuenMatKhau() => View(new QuenMatKhauViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuenMatKhau(QuenMatKhauViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = await api.PostAsync<object>("api/xac-thuc/quen-mat-khau", new { email = vm.Email });

            if (!kq.ThanhCong)
            {
                // Chỉ có lỗi kỹ thuật (API tắt, 429...). Email sai hay đúng API đều trả 200
                ModelState.AddModelError("", kq.ThongBao ?? "Không gửi được yêu cầu");
                return View(vm);
            }

            ViewData["DaGui"] = true;
            return View(vm);
        }

        // ---------- Đặt lại mật khẩu (cũng dùng để kích hoạt tài khoản Admin tạo) ----------

        [HttpGet]
        public IActionResult DatLaiMatKhau(string? token)
            => View(new DatLaiMatKhauViewModel { Token = token ?? "" });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatLaiMatKhau(DatLaiMatKhauViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = await api.PostAsync<object>("api/xac-thuc/dat-lai-mat-khau",
                new { token = vm.Token, matKhauMoi = vm.MatKhauMoi });

            if (!kq.ThanhCong)
            {
                ThemLoiApiVaoForm(kq.ThongBao, kq.LoiTheoTruong);
                return View(vm);
            }

            // Đổi mật khẩu xong thì mọi phiên cũ bị thu hồi → xoá luôn cookie nếu đang đăng nhập
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["ThongBao"] = "Đặt mật khẩu thành công. Hãy đăng nhập bằng mật khẩu mới.";
            return RedirectToAction(nameof(DangNhap));
        }

        // ---------- Không có quyền ----------

        [HttpGet]
        public IActionResult KhongCoQuyen() => View();

        // ---------- Hàm phụ ----------

        // Lưu thông tin người dùng + 2 token vào cookie đăng nhập (đã mã hoá)
        private async Task GhiCookieDangNhapAsync(KetQuaDangNhap kq)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, kq.TaiKhoan.Id.ToString()),
                new(ClaimTypes.Name, kq.TaiKhoan.HoTen),
                new(ClaimTypes.Email, kq.TaiKhoan.Email),
                new(ClaimTypes.Role, kq.TaiKhoan.VaiTro)
            };
            var nguoiDung = new ClaimsPrincipal(
                new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

            var thuocTinh = new AuthenticationProperties
            {
                IsPersistent = true,                   // đóng trình duyệt vẫn còn đăng nhập
                ExpiresUtc = kq.RefreshTokenHetHan
            };
            thuocTinh.StoreTokens(
            [
                new AuthenticationToken { Name = "access_token", Value = kq.AccessToken },
                new AuthenticationToken { Name = "refresh_token", Value = kq.RefreshToken },
                new AuthenticationToken { Name = "expires_at",
                    Value = kq.AccessTokenHetHan.ToString("o", CultureInfo.InvariantCulture) }
            ]);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, nguoiDung, thuocTinh);
        }

        // Đưa lỗi API (title + errors theo trường) lên form
        private void ThemLoiApiVaoForm(string? thongBao, Dictionary<string, string[]> loiTheoTruong)
        {
            if (loiTheoTruong.Count == 0)
            {
                ModelState.AddModelError("", thongBao ?? "Đã xảy ra lỗi");
                return;
            }
            foreach (var (truong, dsLoi) in loiTheoTruong)
                foreach (var loi in dsLoi)
                    ModelState.AddModelError(truong, loi);   // "Email" của API khớp với thuộc tính Email của ViewModel
        }
    }
}