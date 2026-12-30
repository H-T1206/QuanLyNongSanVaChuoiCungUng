app.controller("DaiLySieuThiCtrl", function ($scope, $http) {
    // Hai tab có cột và form giống nhau, chỉ khác các thông tin này
    $scope.tabs = [
        { api: "dai-ly", ten: "đại lý", tieuDe: "Đại lý", vaiTro: "DAI_LY", bang: "DaiLy" },
        { api: "sieu-thi", ten: "siêu thị", tieuDe: "Siêu thị", vaiTro: "SIEU_THI", bang: "SieuThi" }
    ];

    // ---------- Đổi tab ----------
    $scope.doiTab = function (tab) {
        $scope.tab = tab;
        $scope.timKiem = { tuKhoa: "", coTaiKhoan: "", sapXep: "" };
        $scope.thongBao = $scope.loi = null;
        $scope.kq = null;
        $scope.dongForm();
        $scope.huyXoa();
        taiTaiKhoan();
        $scope.taiTrang(1);
    };

    // Tài khoản để chọn: tab Đại lý chỉ lấy vai trò Đại lý, tab Siêu thị chỉ lấy Siêu thị
    function taiTaiKhoan() {
        $http.get(API_URL + "tai-khoan", { params: { vaiTro: $scope.tab.vaiTro, biKhoa: false, soDong: 100 } })
            .then(function (res) { $scope.taiKhoans = res.data.duLieu; })
            .catch(function (res) { $scope.loi = docLoi(res); });
    }

    // ---------- Xem, tìm kiếm ----------
    $scope.taiTrang = function (trang) {
        var thamSo = {
            trang: trang,
            soDong: 20,
            tuKhoa: $scope.timKiem.tuKhoa || null,
            coTaiKhoan: $scope.timKiem.coTaiKhoan || null,
            sapXep: $scope.timKiem.sapXep || null
        };
        $http.get(API_URL + $scope.tab.api, { params: thamSo })
            .then(function (res) { $scope.kq = res.data; })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Thêm và sửa dùng chung 1 form ----------
    $scope.moFormThem = function () { moForm({ taiKhoanQuanLyId: null }); };
    $scope.moFormSua = function (dt) { moForm(angular.copy(dt)); };
    $scope.dongForm = function () { $scope.hienForm = false; };

    function moForm(duLieu) {
        $scope.thongBao = $scope.loi = null;
        $scope.form = duLieu;
        $scope.f.$setPristine();
        $scope.hienForm = true;
        window.scrollTo(0, 0);
    }

    $scope.luu = function () {
        $scope.thongBao = $scope.loi = null;
        var dt = $scope.form;
        var diaChi = API_URL + $scope.tab.api;          // .../api/dai-ly hoặc .../api/sieu-thi
        var goiApi = dt.id
            ? $http.put(diaChi + "/" + dt.id, dt)       // có id: sửa
            : $http.post(diaChi, dt);                   // chưa có id: thêm

        goiApi
            .then(function () {
                $scope.thongBao = (dt.id ? "Đã sửa " : "Đã thêm ") + $scope.tab.ten + " " + dt.ten;
                $scope.dongForm();
                $scope.taiTrang(dt.id ? $scope.kq.trang : 1);
            })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Xoá ----------
    $scope.hoiXoa = function (dt) { $scope.dangXoa = dt.id; };
    $scope.huyXoa = function () { $scope.dangXoa = null; };

    $scope.xoa = function (dt) {
        $scope.thongBao = $scope.loi = null;
        $http.delete(API_URL + $scope.tab.api + "/" + dt.id)
            .then(function () { $scope.thongBao = "Đã xoá " + $scope.tab.ten + " " + dt.ten; })
            .catch(function (res) { $scope.loi = docLoi(res); })
            .finally(function () {
                $scope.huyXoa();
                $scope.taiTrang(1);
            });
    };

    $scope.doiTab($scope.tabs[0]);   // mở trang là vào tab Đại lý
});