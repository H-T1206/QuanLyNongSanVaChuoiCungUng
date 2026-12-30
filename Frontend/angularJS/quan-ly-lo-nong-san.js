// Mã trạng thái của lô → chữ và màu hiện ra trang
var TRANG_THAI_LO = {
    DA_DANG_KY: { ten: "Đã đăng ký", mau: "bg-secondary" },
    DA_KIEM_DINH: { ten: "Đã kiểm định", mau: "bg-success" },
    TRONG_KHO: { ten: "Trong kho", mau: "bg-primary" },
    DANG_VAN_CHUYEN: { ten: "Đang vận chuyển", mau: "bg-info text-dark" },
    TAI_SIEU_THI: { ten: "Tại siêu thị", mau: "bg-success" },
    BI_KHOA: { ten: "Bị khoá", mau: "bg-danger" },
    HET_HAN: { ten: "Hết hạn", mau: "bg-dark" }
};

// Mã sự kiện trong hành trình → chữ
var SU_KIEN = {
    DANG_KY: "Đăng ký lô", KIEM_DINH: "Kiểm định đạt", BI_KHOA: "Kiểm định không đạt",
    NHAP_KHO: "Nhập kho", XUAT_KHO: "Xuất kho", VAN_CHUYEN: "Vận chuyển",
    DA_GIAO: "Đã đến siêu thị", HET_HAN: "Hết hạn"
};

// ==================== TRANG DANH SÁCH, ĐĂNG KÝ, SỬA LÔ ====================
app.controller("LoNongSanCtrl", function ($scope, $http, $filter, $location) {
    $scope.trangThaiLo = TRANG_THAI_LO;
    $scope.laNongDan = layPhien().taiKhoan.vaiTro === "NONG_DAN";
    $scope.homNay = $filter("date")(new Date(), "yyyy-MM-dd");
    $scope.timKiem = { tuKhoa: "", trangThai: null, sanPhamId: null, sapXep: "" };
    $scope.form = {};

    // ---------- Xem, tìm kiếm danh sách lô ----------
    $scope.taiTrang = function (trang) {
        var thamSo = {
            trang: trang,
            soDong: 20,
            tuKhoa: $scope.timKiem.tuKhoa || null,
            trangThai: $scope.timKiem.trangThai,
            sanPhamId: $scope.timKiem.sanPhamId,
            sapXep: $scope.timKiem.sapXep || null
        };
        $http.get(API_URL + "lo-nong-san", { params: thamSo })
            .then(function (res) { $scope.kq = res.data; })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Dữ liệu cho các ô chọn ----------
    $http.get(API_URL + "san-pham/tat-ca")
        .then(function (res) { $scope.sanPhams = res.data; });

    if ($scope.laNongDan) {
        $http.get(API_URL + "trang-trai", { params: { soDong: 100 } })
            .then(function (res) { $scope.trangTrais = res.data.duLieu; });
    }

    // ---------- Đăng ký và sửa dùng chung 1 form ----------
    $scope.moFormDangKy = function () { moForm({}); };
    $scope.moFormSua = function (lo) {
        var form = angular.copy(lo);
        form.ngayThuHoach = new Date(lo.ngayThuHoach + "T00:00:00");   // ô ngày cần kiểu Date
        moForm(form);
    };
    $scope.dongForm = function () { $scope.hienForm = false; };

    function moForm(duLieu) {
        $scope.thongBao = $scope.loi = null;
        $scope.form = duLieu;
        $scope.f.$setPristine();
        $scope.hienForm = true;
        window.scrollTo(0, 0);
    }

    // Tính thử hạn sử dụng cho nông dân xem trước, số chính thức do API tính
    $scope.hanDuKien = function () {
        var sanPham = ($scope.sanPhams || []).find(function (sp) { return sp.id === $scope.form.sanPhamId; });
        if (!sanPham || !$scope.form.ngayThuHoach) return "";
        var han = new Date($scope.form.ngayThuHoach);
        han.setDate(han.getDate() + sanPham.soNgayBaoQuan);
        return $filter("date")(han, "dd/MM/yyyy");
    };

    $scope.luu = function () {
        $scope.thongBao = $scope.loi = null;
        var lo = $scope.form;
        var duLieu = {
            trangTraiId: lo.trangTraiId,
            sanPhamId: lo.sanPhamId,
            ngayThuHoach: $filter("date")(lo.ngayThuHoach, "yyyy-MM-dd"),   // chỉ gửi ngày, không gửi giờ
            soLuong: lo.soLuong,
            ghiChu: lo.ghiChu
        };

        if (lo.id) {
            $http.put(API_URL + "lo-nong-san/" + lo.id, duLieu)
                .then(function () {
                    $scope.thongBao = "Đã sửa lô " + lo.ma;
                    $scope.dongForm();
                    $scope.taiTrang($scope.kq.trang);
                })
                .catch(function (res) { $scope.loi = docLoi(res); });
        } else {
            $http.post(API_URL + "lo-nong-san", duLieu)
                .then(function (res) {
                    // Đăng ký xong thì sang trang chi tiết để tải giấy chứng nhận
                    datThongBao("Đã đăng ký lô " + res.data.ma + ". Có giấy chứng nhận thì tải lên bên dưới.");
                    $location.path("/quan-ly-lo-nong-san/" + res.data.id);
                })
                .catch(function (res) { $scope.loi = docLoi(res); });
        }
    };

    $scope.taiTrang(1);
});

// ==================== TRANG CHI TIẾT LÔ ====================
app.controller("ChiTietLoCtrl", function ($scope, $http, $filter, $routeParams) {
    var diaChi = API_URL + "lo-nong-san/" + $routeParams.id;   // id lấy từ địa chỉ trang

    $scope.trangThaiLo = TRANG_THAI_LO;
    $scope.suKien = SU_KIEN;
    $scope.laAdmin = layPhien().taiKhoan.vaiTro === "ADMIN";
    $scope.laNongDan = layPhien().taiKhoan.vaiTro === "NONG_DAN";
    $scope.loaiGiays = ["VietGAP", "GlobalGAP", "Hữu cơ", "Khác"];
    $scope.homNay = $filter("date")(new Date(), "yyyy-MM-dd");
    $scope.giay = {};
    $scope.thongBao = layThongBao();

    // ---------- Thông tin lô, hành trình, giấy chứng nhận ----------
    $http.get(diaChi)
        .then(function (res) {
            $scope.lo = res.data;
            $scope.suaDuoc = $scope.laNongDan && res.data.trangThai === "DA_DANG_KY";
            taiGiay();
            $http.get(diaChi + "/hanh-trinh").then(function (res) { $scope.hanhTrinh = res.data; });
        })
        .catch(function (res) { $scope.loi = docLoi(res); });

    function taiGiay() {
        $http.get(diaChi + "/giay-chung-nhan").then(function (res) { $scope.giays = res.data; });
    }

    // ---------- Tải lên giấy chứng nhận ----------
    $scope.taiLen = function (formGiay) {
        $scope.thongBao = $scope.loi = null;

        var tep = document.getElementById("tep").files[0];
        if (!tep) { $scope.loi = "Vui lòng chọn tệp chứng nhận"; return; }
        if (tep.size > 5 * 1024 * 1024) { $scope.loi = "Tệp tối đa 5 MB"; return; }

        // Gửi tệp thì dùng FormData, giống form-data trên Postman
        var duLieu = new FormData();
        duLieu.append("loai", $scope.giay.loai);
        duLieu.append("soHieu", $scope.giay.soHieu || "");
        duLieu.append("noiCap", $scope.giay.noiCap || "");
        duLieu.append("ngayCap", $filter("date")($scope.giay.ngayCap, "yyyy-MM-dd") || "");
        duLieu.append("tep", tep);

        $http.post(diaChi + "/giay-chung-nhan", duLieu, {
            headers: { "Content-Type": undefined },      // để trình duyệt tự đặt kiểu form-data
            transformRequest: angular.identity           // không đổi dữ liệu sang JSON
        })
            .then(function () {
                $scope.thongBao = "Đã tải lên giấy chứng nhận";
                $scope.giay = {};
                document.getElementById("tep").value = "";
                formGiay.$setPristine();     // xoá các dòng báo đỏ
                taiGiay();
            })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    // ---------- Xem tệp: tải về kèm token rồi mở ở tab mới ----------
    $scope.xemTep = function (g) {
        var tabMoi = window.open("");
        $http.get(diaChi + "/giay-chung-nhan/" + g.id + "/tep", { responseType: "blob" })
            .then(function (res) { tabMoi.location = URL.createObjectURL(res.data); })
            .catch(function () {
                tabMoi.close();
                $scope.loi = "Không mở được tệp chứng nhận";
            });
    };

    // ---------- Xoá giấy ----------
    $scope.hoiXoa = function (g) { $scope.dangXoa = g.id; };
    $scope.huyXoa = function () { $scope.dangXoa = null; };

    $scope.xoa = function (g) {
        $scope.thongBao = $scope.loi = null;
        $http.delete(diaChi + "/giay-chung-nhan/" + g.id)
            .then(function () { $scope.thongBao = "Đã xoá giấy chứng nhận " + g.loai; })
            .catch(function (res) { $scope.loi = docLoi(res); })
            .finally(function () {
                $scope.huyXoa();
                taiGiay();
            });
    };
});