app.controller("DatLaiMatKhauCtrl", function ($scope, $http, $location) {
    $scope.token = $location.search().token;   // phần ?token=... trong liên kết email
    $scope.form = {};

    $scope.luu = function () {
        $scope.loi = null;
        $http.post(API_URL + "xac-thuc/dat-lai-mat-khau", { token: $scope.token, matKhauMoi: $scope.form.matKhau })
            .then(function () {
                xoaPhien();   // đổi mật khẩu xong thì phải đăng nhập lại
                datThongBao("Đặt mật khẩu thành công. Hãy đăng nhập bằng mật khẩu mới.");
                $location.path("/dang-nhap").search({});   // search({}) bỏ token khỏi địa chỉ
            })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };
});