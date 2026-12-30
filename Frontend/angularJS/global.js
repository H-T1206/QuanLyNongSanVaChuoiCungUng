var API_URL = "https://localhost:7007/api/";   // địa chỉ gateway

var TEN_VAI_TRO = {
    ADMIN: "Quản trị viên",
    NONG_DAN: "Nông dân",
    DAI_LY: "Đại lý",
    SIEU_THI: "Siêu thị"
};

var app = angular.module("agriApp", ["ngRoute"]);

// ---------- Địa chỉ nào mở trang nào ----------
// congKhai: chưa đăng nhập cũng xem được; vaiTro: chỉ các vai trò này được vào
app.config(function ($routeProvider) {
    $routeProvider
        .when("/dang-nhap", { templateUrl: "views/xac-thuc/dang-nhap.html", controller: "LoginCtrl", congKhai: true })
        .when("/dang-ky", { templateUrl: "views/xac-thuc/dang-ky.html", controller: "DangKyCtrl", congKhai: true })
        .when("/quen-mat-khau", { templateUrl: "views/xac-thuc/quen-mat-khau.html", controller: "QuenMatKhauCtrl", congKhai: true })
        .when("/dat-lai-mat-khau", { templateUrl: "views/xac-thuc/dat-lai-mat-khau.html", controller: "DatLaiMatKhauCtrl", congKhai: true })
        .when("/khong-co-quyen", { templateUrl: "views/xac-thuc/khong-co-quyen.html", congKhai: true })
        .when("/trang-chu", { templateUrl: "views/trang-chu/trang-chu.html", controller: "TrangChuCtrl" })
        .when("/quan-ly-lo-nong-san", { templateUrl: "views/quan-ly-lo-nong-san/danh-sach.html", controller: "LoNongSanCtrl" })
        .when("/quan-ly-lo-nong-san/:id", { templateUrl: "views/quan-ly-lo-nong-san/chi-tiet.html", controller: "ChiTietLoCtrl" })
        .when("/quan-ly-trang-trai", { templateUrl: "views/quan-ly-trang-trai/danh-sach.html", controller: "TrangTraiCtrl", vaiTro: ["ADMIN", "NONG_DAN"] })
        .when("/quan-ly-san-pham", { templateUrl: "views/quan-ly-san-pham/danh-sach.html", controller: "SanPhamCtrl", vaiTro: "ADMIN" })
        .when("/quan-ly-dai-ly-sieu-thi", { templateUrl: "views/quan-ly-dai-ly-sieu-thi/danh-sach.html", controller: "DaiLySieuThiCtrl", vaiTro: "ADMIN" })
        .when("/quan-ly-tai-khoan", { templateUrl: "views/quan-ly-tai-khoan/danh-sach.html", controller: "TaiKhoanCtrl", vaiTro: "ADMIN" })
        .when("/nhat-ky", { templateUrl: "views/nhat-ky/danh-sach.html", controller: "NhatKyCtrl", vaiTro: "ADMIN" })
        .otherwise({ redirectTo: "/trang-chu" });
});

// ---------- Kiểm tra quyền trước khi mở mỗi trang ----------
app.run(function ($rootScope, $location) {
    $rootScope.$on("$routeChangeStart", function (suKien, tiepTheo) {
        var trang = tiepTheo.$$route;
        var phien = layPhien();
        if (!trang || trang.congKhai) return;              // trang công khai: cho vào

        if (!phien) {                                      // chưa đăng nhập
            suKien.preventDefault();
            $location.path("/dang-nhap");
        } else if (trang.vaiTro && trang.vaiTro.indexOf(phien.taiKhoan.vaiTro) < 0) {   // sai vai trò
            suKien.preventDefault();
            $location.path("/khong-co-quyen");
        }
    });
});

// ---------- Phiên đăng nhập, lưu trong localStorage ----------
function layPhien() { return JSON.parse(localStorage.getItem("agri.phien")); }   // chưa đăng nhập thì là null
function luuPhien(phien) { localStorage.setItem("agri.phien", JSON.stringify(phien)); }
function xoaPhien() { localStorage.removeItem("agri.phien"); }

// ---------- Thông báo mang sang trang sau ----------
function datThongBao(chu) { sessionStorage.setItem("thongBao", chu); }
function layThongBao() {
    var chu = sessionStorage.getItem("thongBao");
    sessionStorage.removeItem("thongBao");
    return chu;
}

// ---------- Đổi lỗi API thành câu để hiện ra trang ----------
function docLoi(res) {
    if (res.status <= 0) return "Không kết nối được tới máy chủ API. Kiểm tra API đã chạy chưa.";
    if (res.status === 429) return "Bạn thao tác quá nhanh, vui lòng thử lại sau 1 phút";
    var d = res.data || {};
    if (d.errors) return Object.values(d.errors).flat().join(". ");   // lỗi từng ô nhập
    if (d.title) return d.title;
    return res.status === 403 ? "Bạn không có quyền thực hiện thao tác này" : "Đã xảy ra lỗi";
}

// ---------- Đổi giờ UTC của API sang giờ Việt Nam ----------
app.filter("ngayGio", function ($filter) {
    return function (chuoi) {
        if (!chuoi) return "";
        if (!/Z$/.test(chuoi)) chuoi += "Z";
        return $filter("date")(new Date(chuoi), "dd/MM/yyyy HH:mm");
    };
});