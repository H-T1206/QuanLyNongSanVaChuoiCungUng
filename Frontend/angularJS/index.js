app.controller("TrangChuCtrl", function ($scope) {
    $scope.tk = layPhien().taiKhoan;
    $scope.vaiTro = TEN_VAI_TRO[$scope.tk.vaiTro];
});