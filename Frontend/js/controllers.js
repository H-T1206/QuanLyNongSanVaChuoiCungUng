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

app.controller("DangNhapController", function ($scope, $location, XacThuc, DocLoi, ThongBao) {
    if (XacThuc.daDangNhap()) { $location.path("/trang-chu"); return; }

    $scope.thongBao = ThongBao.lay();   // "Đăng ký thành công...", nếu có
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

// ---------- Đăng ký ----------
app.controller("DangKyController", function ($scope, $http, $location, API_URL, XacThuc, DocLoi, ThongBao) {
    if (XacThuc.daDangNhap()) { $location.path("/trang-chu"); return; }

    $scope.form = {};
    $scope.dangGui = false;

    $scope.gui = function () {
        $scope.loi = null;
        $scope.dangGui = true;
        $http.post(API_URL + "xac-thuc/dang-ky", {
            email: $scope.form.email,
            hoTen: $scope.form.hoTen,
            soDienThoai: $scope.form.soDienThoai || null,   // để trống thì gửi null
            matKhau: $scope.form.matKhau
        })
            .then(function () {
                ThongBao.dat("Đăng ký thành công. Hãy đăng nhập bằng tài khoản vừa tạo.");
                $location.path("/dang-nhap");
            })
            .catch(function (res) { $scope.loi = DocLoi(res).thongBao; })
            .finally(function () { $scope.dangGui = false; });
    };
});

// ---------- Quên mật khẩu ----------
app.controller("QuenMatKhauController", function ($scope, $http, API_URL, DocLoi) {
    $scope.form = {};
    $scope.daGui = false;
    $scope.dangGui = false;

    $scope.gui = function () {
        $scope.loi = null;
        $scope.dangGui = true;
        $http.post(API_URL + "xac-thuc/quen-mat-khau", { email: $scope.form.email })
            .then(function () { $scope.daGui = true; })
            .catch(function (res) { $scope.loi = DocLoi(res).thongBao; })
            .finally(function () { $scope.dangGui = false; });
    };
});

// ---------- Đặt lại mật khẩu (cũng dùng để kích hoạt tài khoản Admin tạo) ----------
app.controller("DatLaiMatKhauController", function ($scope, $http, $location, API_URL, XacThuc, DocLoi, ThongBao) {
    $scope.token = $location.search().token;   // lấy phần ?token=... trong liên kết email
    $scope.form = {};
    $scope.dangGui = false;

    $scope.gui = function () {
        $scope.loi = null;
        $scope.dangGui = true;
        $http.post(API_URL + "xac-thuc/dat-lai-mat-khau", { token: $scope.token, matKhauMoi: $scope.form.matKhau })
            .then(function () {
                XacThuc.xoa();   // API đã thu hồi mọi phiên cũ
                ThongBao.dat("Đặt mật khẩu thành công. Hãy đăng nhập bằng mật khẩu mới.");
                $location.search({}).path("/dang-nhap");   // bỏ mã khỏi thanh địa chỉ
            })
            .catch(function (res) { $scope.loi = DocLoi(res).thongBao; })
            .finally(function () { $scope.dangGui = false; });
    };
});
