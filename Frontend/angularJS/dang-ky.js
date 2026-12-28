app.controller("DangKyCtrl", function ($scope, $http, $location) {
    $scope.form = {};

    $scope.dangKy = function () {
        $scope.loi = null;
        $http.post(API_URL + "xac-thuc/dang-ky", $scope.form)
            .then(function () {
                datThongBao("Đăng ký thành công. Hãy đăng nhập bằng tài khoản vừa tạo.");
                $location.path("/dang-nhap");
            })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };
});