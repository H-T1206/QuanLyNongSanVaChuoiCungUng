app.controller("LoginCtrl", function ($scope, $http, $location) {
    if (layPhien()) { $location.path("/trang-chu"); return; }   // đã đăng nhập rồi

    $scope.thongBao = layThongBao();
    $scope.form = {};

    $scope.dangNhap = function () {
        $scope.loi = null;
        $http.post(API_URL + "xac-thuc/dang-nhap", $scope.form)
            .then(function (res) {
                luuPhien(res.data);
                $location.path("/trang-chu");
            })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };
});