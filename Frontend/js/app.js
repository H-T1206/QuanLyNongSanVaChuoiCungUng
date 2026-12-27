var app = angular.module("agriApp", ["ngRoute"]);

// Mọi request đều đi qua gateway
app.constant("API_URL", "https://localhost:7007/api/");

app.constant("TEN_VAI_TRO", {
    ADMIN: "Quản trị viên",
    NONG_DAN: "Nông dân",
    DAI_LY: "Đại lý",
    SIEU_THI: "Siêu thị"
});

app.config(function ($routeProvider, $httpProvider) {
    // congKhai: không cần đăng nhập; vaiTro: chỉ các vai trò này được vào
    $routeProvider
        .when("/dang-nhap", { templateUrl: "views/dang-nhap.html", controller: "DangNhapController", congKhai: true })
        .when("/dang-ky", { templateUrl: "views/dang-ky.html", controller: "DangKyController", congKhai: true })
        .when("/quen-mat-khau", { templateUrl: "views/quen-mat-khau.html", controller: "QuenMatKhauController", congKhai: true })
        .when("/dat-lai-mat-khau", { templateUrl: "views/dat-lai-mat-khau.html", controller: "DatLaiMatKhauController", congKhai: true })
        .when("/trang-chu", { templateUrl: "views/trang-chu.html", controller: "TrangChuController" })
        .when("/khong-co-quyen", { templateUrl: "views/khong-co-quyen.html", congKhai: true })
        .otherwise({ redirectTo: "/trang-chu" });

    $httpProvider.interceptors.push("GanTokenInterceptor");
});

// Chặn trang trước khi mở: tương đương [Authorize] và [Authorize(Roles = ...)] bên MVC
app.run(function ($rootScope, $location, XacThuc) {
    $rootScope.$on("$routeChangeStart", function (suKien, tiepTheo) {
        var route = tiepTheo.$$route;
        if (!route) return;

        if (!route.congKhai && !XacThuc.daDangNhap()) {
            suKien.preventDefault();
            $location.path("/dang-nhap");
            return;
        }
        if (route.vaiTro && !XacThuc.coVaiTro(route.vaiTro)) {
            suKien.preventDefault();
            $location.path("/khong-co-quyen");
        }
    });
});
