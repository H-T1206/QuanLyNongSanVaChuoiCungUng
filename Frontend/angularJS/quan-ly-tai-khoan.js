app.controller("TaiKhoanCtrl", function ($scope, $http) {
    $scope.vaiTros = TEN_VAI_TRO;
    $scope.idCuaToi = layPhien().taiKhoan.id;
    $scope.timKiem = { tuKhoa: "", vaiTro: null, biKhoa: "" };

    // ---------- Danh sách ----------
    $scope.taiTrang = function (trang) {
        var thamSo = {
            trang: trang,
            soDong: 20,
            tuKhoa: $scope.timKiem.tuKhoa || null,   // null thì không gửi
            vaiTro: $scope.timKiem.vaiTro,
            biKhoa: $scope.timKiem.biKhoa || null
        };
        $http.get(API_URL + "tai-khoan", { params: thamSo })
            .then(function (res) { $scope.kq = res.data; })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Tạo tài khoản ----------
    $scope.moForm = function () {
        $scope.form = { vaiTro: "DAI_LY" };
        $scope.f.$setPristine();   // xoá các dòng báo đỏ của lần trước
        $scope.hienForm = true;
    };
    $scope.dongForm = function () { $scope.hienForm = false; };

    $scope.tao = function () {
        $scope.thongBao = $scope.loi = null;
        $http.post(API_URL + "tai-khoan", $scope.form)
            .then(function () {
                $scope.thongBao = "Đã tạo tài khoản " + $scope.form.email + ". Email kích hoạt đã được gửi.";
                $scope.dongForm();
                $scope.taiTrang(1);
            })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Gán vai trò ----------
    $scope.dangSua = {};   // tài khoản đang gán vai trò, rỗng là không có ai

    $scope.sua = function (tk) {
        $scope.dangSua = { id: tk.id, email: tk.email, vaiTro: tk.vaiTro };
    };
    $scope.huySua = function () { $scope.dangSua = {}; };

    $scope.luuVaiTro = function () {
        var tk = $scope.dangSua;
        capNhat(tk.id + "/vai-tro", { vaiTro: tk.vaiTro }, "Đã đổi vai trò của " + tk.email + " thành " + TEN_VAI_TRO[tk.vaiTro]);
        $scope.huySua();
    };

    // ---------- Khoá, mở khoá ----------
    $scope.khoa = function (tk) {
        capNhat(tk.id + "/khoa", null, "Đã khoá tài khoản " + tk.email);
    };
    $scope.moKhoa = function (tk) {
        capNhat(tk.id + "/mo-khoa", null, "Đã mở khoá tài khoản " + tk.email);
    };

    // Dùng chung cho 3 thao tác trên: gọi API, báo kết quả, tải lại bảng
    function capNhat(duongDan, duLieu, thongBao) {
        $scope.thongBao = $scope.loi = null;
        $http.put(API_URL + "tai-khoan/" + duongDan, duLieu)
            .then(function () { $scope.thongBao = thongBao; })
            .catch(function (res) { $scope.loi = docLoi(res); })
            .finally(function () { $scope.taiTrang($scope.kq.trang); });
    }

    $scope.taiTrang(1);   // mở trang là tải danh sách ngay
});