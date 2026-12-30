app.controller("MenuCtrl", function ($scope, $http, $location) {
    $scope.tenVaiTro = TEN_VAI_TRO;

    // Mục nào có vaiTro thì chỉ vai trò đó mới thấy
    $scope.menu = [
        { ten: "Trang chủ", duongDan: "/trang-chu" },
        { ten: "Quản lý lô nông sản", duongDan: "/quan-ly-lo-nong-san" },
        { ten: "Quản lý thông tin trang trại", duongDan: "/quan-ly-trang-trai", vaiTro: ["ADMIN", "NONG_DAN"] },
        { ten: "Quản lý sản phẩm", duongDan: "/quan-ly-san-pham", vaiTro: "ADMIN" },
        { ten: "Quản lý thông tin đại lý, siêu thị", duongDan: "/quan-ly-dai-ly-sieu-thi", vaiTro: "ADMIN" },
        { ten: "Quản lý tài khoản và phân quyền", duongDan: "/quan-ly-tai-khoan", vaiTro: "ADMIN" },
        { ten: "Nhật ký hệ thống", duongDan: "/nhat-ky", vaiTro: "ADMIN" }
    ];

    // Mỗi lần chuyển trang: cập nhật người đăng nhập và mục menu đang mở
    $scope.$on("$routeChangeSuccess", function () {
        $scope.phien = layPhien();
        $scope.dangMo = $location.path();
    });

    $scope.dangXuat = function () {
        $http.post(API_URL + "xac-thuc/dang-xuat", { refreshToken: layPhien().refreshToken })
            .finally(function () {
                xoaPhien();
                $location.path("/dang-nhap");
            });
    };
});