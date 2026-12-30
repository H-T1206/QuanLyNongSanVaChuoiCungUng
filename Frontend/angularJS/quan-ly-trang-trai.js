var TINH_THANH = [
    "An Giang", "Bắc Ninh", "Cà Mau", "Cần Thơ", "Cao Bằng", "Đà Nẵng", "Đắk Lắk", "Điện Biên", "Đồng Nai",
    "Đồng Tháp", "Gia Lai", "Hà Nội", "Hà Tĩnh", "Hải Phòng", "Huế", "Hưng Yên", "Khánh Hoà", "Lai Châu",
    "Lâm Đồng", "Lạng Sơn", "Lào Cai", "Nghệ An", "Ninh Bình", "Phú Thọ", "Quảng Ngãi", "Quảng Ninh", "Quảng Trị",
    "Sơn La", "Tây Ninh", "Thái Nguyên", "Thanh Hoá", "TP Hồ Chí Minh", "Tuyên Quang", "Vĩnh Long"
];

app.controller("TrangTraiCtrl", function ($scope, $http) {
    $scope.tinhs = TINH_THANH;
    $scope.laAdmin = layPhien().taiKhoan.vaiTro === "ADMIN";
    $scope.timKiem = { tuKhoa: "", tinh: null, sapXep: "" };

    // ---------- Tìm kiếm trang trại ----------
    // Nông dân gọi cùng API này nhưng API chỉ trả trang trại của chính họ
    $scope.taiTrang = function (trang) {
        var thamSo = {
            trang: trang,
            soDong: 20,
            tuKhoa: $scope.timKiem.tuKhoa || null,
            tinh: $scope.timKiem.tinh,
            sapXep: $scope.timKiem.sapXep || null
        };
        $http.get(API_URL + "trang-trai", { params: thamSo })
            .then(function (res) { $scope.kq = res.data; })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Admin: tải danh sách nông dân để chọn chủ trang trại ----------
    if ($scope.laAdmin) {
        $http.get(API_URL + "tai-khoan", { params: { vaiTro: "NONG_DAN", biKhoa: false, soDong: 100 } })
            .then(function (res) { $scope.nongDans = res.data.duLieu; })
            .catch(function (res) { $scope.loi = docLoi(res); });
    }

    // ---------- Thêm và sửa dùng chung 1 form ----------
    $scope.moFormThem = function () { moForm({}); };
    $scope.moFormSua = function (tt) { moForm(angular.copy(tt)); };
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
        var tt = $scope.form;
        var goiApi = tt.id
            ? $http.put(API_URL + "trang-trai/" + tt.id, tt)     // có id: sửa
            : $http.post(API_URL + "trang-trai", tt);            // chưa có id: thêm

        goiApi
            .then(function () {
                $scope.thongBao = (tt.id ? "Đã sửa trang trại " : "Đã thêm trang trại ") + tt.ten;
                $scope.dongForm();
                $scope.taiTrang(tt.id ? $scope.kq.trang : 1);
            })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Xoá ----------
    $scope.dangXoa = null;   // id trang trại đang hỏi xoá

    $scope.hoiXoa = function (tt) { $scope.dangXoa = tt.id; };
    $scope.huyXoa = function () { $scope.dangXoa = null; };

    $scope.xoa = function (tt) {
        $scope.thongBao = $scope.loi = null;
        $http.delete(API_URL + "trang-trai/" + tt.id)
            .then(function () { $scope.thongBao = "Đã xoá trang trại " + tt.ten; })
            .catch(function (res) { $scope.loi = docLoi(res); })
            .finally(function () {
                $scope.huyXoa();
                $scope.taiTrang(1);
            });
    };

    $scope.taiTrang(1);
});