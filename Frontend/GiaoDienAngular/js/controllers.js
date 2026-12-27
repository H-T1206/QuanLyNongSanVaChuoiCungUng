// Khung trang: menu, tên vai trò, đăng xuất
app.controller("KhungController", function ($scope, $location, XacThuc, TEN_VAI_TRO) {
    $scope.xacThuc = XacThuc;

    // (Tên, đường dẫn, vai trò) – giống danh sách menu đầu _Layout.cshtml
    $scope.menu = [
        { ten: "Trang chủ", duongDan: "/trang-chu" }
    ];

    $scope.tenVaiTro = function (ma) { return TEN_VAI_TRO[ma] || ma; };
    $scope.dangO = function (duongDan) { return $location.path().indexOf(duongDan) === 0; };

    $scope.dangXuat = function () {
        XacThuc.dangXuat().then(function () { $location.path("/dang-nhap"); });
    };
});

app.controller("DangNhapController", function ($scope, $location, XacThuc, DocLoi) {
    if (XacThuc.daDangNhap()) { $location.path("/trang-chu"); return; }

    $scope.form = { email: "", matKhau: "" };
    $scope.dangGui = false;

    $scope.gui = function () {
        $scope.loi = null;
        $scope.dangGui = true;
        XacThuc.dangNhap($scope.form.email, $scope.form.matKhau)
            .then(function () { $location.path("/trang-chu"); })
            .catch(function (res) { $scope.loi = DocLoi(res).thongBao; })
            .finally(function () { $scope.dangGui = false; });
    };
});

app.controller("TrangChuController", function ($scope, XacThuc, TEN_VAI_TRO) {
    var tk = XacThuc.phien().taiKhoan;
    $scope.tk = tk;
    $scope.vaiTro = TEN_VAI_TRO[tk.vaiTro] || tk.vaiTro;
});
