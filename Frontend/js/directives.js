// Biểu tượng con mắt dạng nét (bộ Feather Icons, giấy phép MIT)
var ICON_MAT_MO =
    '<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" ' +
    'stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' +
    '<path d="M1 12s4-7 11-7 11 7 11 7-4 7-11 7S1 12 1 12z"/><circle cx="12" cy="12" r="3"/></svg>';

var ICON_MAT_DONG =
    '<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" ' +
    'stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' +
    '<path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94' +
    'M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19' +
    'm-6.72-1.07a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg>';

// Thêm nút con mắt cho ô mật khẩu. Cách dùng: <input type="password" ... nut-xem-mat-khau />
app.directive("nutXemMatKhau", function () {
    return {
        restrict: "A",   // dùng như một thuộc tính của thẻ
        link: function (scope, element) {
            var o = element[0];

            var nhom = document.createElement("div");
            nhom.className = "input-group";
            o.parentNode.insertBefore(nhom, o);
            nhom.appendChild(o);

            var nut = document.createElement("button");
            nut.type = "button";
            nut.className = "btn btn-outline-secondary d-flex align-items-center";
            nut.tabIndex = -1;
            nhom.appendChild(nut);

            function ve() {
                var dangAn = o.type === "password";
                nut.innerHTML = dangAn ? ICON_MAT_MO : ICON_MAT_DONG;
                nut.title = dangAn ? "Hiện mật khẩu" : "Ẩn mật khẩu";
                nut.setAttribute("aria-label", nut.title);
            }
            nut.addEventListener("click", function () {
                o.type = o.type === "password" ? "text" : "password";
                ve();
            });
            ve();
        }
    };
});
