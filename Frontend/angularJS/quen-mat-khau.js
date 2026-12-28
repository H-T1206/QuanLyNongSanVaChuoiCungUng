app.controller("QuenMatKhauCtrl", function ($scope, $http) {
    $scope.form = {};

    $scope.gui = function () {
        $scope.loi = null;
        $http.post(API_URL + "xac-thuc/quen-mat-khau", $scope.form)
            .then(function () { $scope.daGui = true; })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };
});