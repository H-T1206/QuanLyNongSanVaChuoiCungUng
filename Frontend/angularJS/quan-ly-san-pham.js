app.controller("SanPhamCtrl", function ($scope, $http) {
    $scope.nhoms = ["Rau", "Quả", "Củ", "Hạt", "Nấm", "Khác"];
    $scope.donViTinhs = ["kg", "tấn", "tạ", "bó", "quả", "thùng"];
    $scope.timKiem = { tuKhoa: "", nhom: null, sapXep: "" };

    // ---------- Xem, tìm kiếm sản phẩm ----------
    $scope.taiTrang = function (trang) {
        var thamSo = {
            trang: trang,
            soDong: 20,
            tuKhoa: $scope.timKiem.tuKhoa || null,   // null thì không gửi
            nhom: $scope.timKiem.nhom,
            sapXep: $scope.timKiem.sapXep || null
        };
        $http.get(API_URL + "san-pham", { params: thamSo })
            .then(function (res) { $scope.kq = res.data; })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Thêm và sửa dùng chung 1 form ----------
    $scope.moFormThem = function () {
        moForm({ donViTinh: "kg", soNgayBaoQuan: 7 });      // chưa có id: thêm mới
    };
    $scope.moFormSua = function (sp) {
        moForm(angular.copy(sp));   // chép ra bản riêng, gõ trên form thì bảng chưa đổi
    };
    $scope.dongForm = function () { $scope.hienForm = false; };

    function moForm(duLieu) {
        $scope.thongBao = $scope.loi = null;
        $scope.form = duLieu;
        $scope.f.$setPristine();   // xoá các dòng báo đỏ của lần trước
        $scope.hienForm = true;
        window.scrollTo(0, 0);     // form nằm đầu trang
    }

    $scope.luu = function () {
        $scope.thongBao = $scope.loi = null;
        var sp = $scope.form;
        var goiApi = sp.id
            ? $http.put(API_URL + "san-pham/" + sp.id, sp)     // có id: sửa
            : $http.post(API_URL + "san-pham", sp);            // chưa có id: thêm

        goiApi
            .then(function () {
                $scope.thongBao = (sp.id ? "Đã sửa sản phẩm " : "Đã thêm sản phẩm ") + sp.ten;
                $scope.dongForm();
                $scope.taiTrang(sp.id ? $scope.kq.trang : 1);
            })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Xoá ----------
    $scope.dangXoa = null;   // id sản phẩm đang hỏi xoá

    $scope.hoiXoa = function (sp) { $scope.dangXoa = sp.id; };
    $scope.huyXoa = function () { $scope.dangXoa = null; };

    $scope.xoa = function (sp) {
        $scope.thongBao = $scope.loi = null;
        $http.delete(API_URL + "san-pham/" + sp.id)
            .then(function () { $scope.thongBao = "Đã xoá sản phẩm " + sp.ten; })
            .catch(function (res) { $scope.loi = docLoi(res); })
            .finally(function () {
                $scope.huyXoa();
                $scope.taiTrang(1);
            });
    };

    $scope.taiTrang(1);   // mở trang là tải danh sách ngay
});