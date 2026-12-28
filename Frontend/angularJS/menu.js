app.controller("MenuCtrl", function ($scope, $http, $location) {
    $scope.tenVaiTro = TEN_VAI_TRO;

    // Mục nào có vaiTro thì chỉ vai trò đó mới thấy
    $scope.menu = [
        { ten: "Trang chủ", duongDan: "/trang-chu" }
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