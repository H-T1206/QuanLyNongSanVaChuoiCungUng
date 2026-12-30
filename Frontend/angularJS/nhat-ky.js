// ---------- Đổi mã trong nhật ký thành chữ dễ đọc ----------
// Thêm chức năng mới thì thêm tên vào 3 danh sách này
var TEN_BANG = {
    TaiKhoan: "Tài khoản",
    SanPham: "Sản phẩm",
    TrangTrai: "Trang trại",
    DaiLy: "Đại lý",
    SieuThi: "Siêu thị",
    LoNongSan: "Lô nông sản",
    GiayChungNhan: "Giấy chứng nhận"
};

var HANH_DONG = {
    DANG_NHAP: { ten: "Đăng nhập", mau: "bg-secondary" },
    DANG_KY: { ten: "Đăng ký", mau: "bg-success" },
    TAO_TAI_KHOAN: { ten: "Tạo tài khoản", mau: "bg-success" },
    KHOA_TAI_KHOAN: { ten: "Khoá tài khoản", mau: "bg-danger" },
    MO_KHOA_TAI_KHOAN: { ten: "Mở khoá tài khoản", mau: "bg-primary" },
    DOI_VAI_TRO: { ten: "Đổi vai trò", mau: "bg-warning text-dark" },
    THEM_SAN_PHAM: { ten: "Thêm sản phẩm", mau: "bg-success" },
    SUA_SAN_PHAM: { ten: "Sửa sản phẩm", mau: "bg-warning text-dark" },
    XOA_SAN_PHAM: { ten: "Xoá sản phẩm", mau: "bg-danger" },
    THEM_TRANG_TRAI: { ten: "Thêm trang trại", mau: "bg-success" },
    SUA_TRANG_TRAI: { ten: "Sửa trang trại", mau: "bg-warning text-dark" },
    XOA_TRANG_TRAI: { ten: "Xoá trang trại", mau: "bg-danger" },
    THEM_DAI_LY: { ten: "Thêm đại lý", mau: "bg-success" },
    SUA_DAI_LY: { ten: "Sửa đại lý", mau: "bg-warning text-dark" },
    XOA_DAI_LY: { ten: "Xoá đại lý", mau: "bg-danger" },
    THEM_SIEU_THI: { ten: "Thêm siêu thị", mau: "bg-success" },
    SUA_SIEU_THI: { ten: "Sửa siêu thị", mau: "bg-warning text-dark" },
    XOA_SIEU_THI: { ten: "Xoá siêu thị", mau: "bg-danger" },
    DANG_KY_LO: { ten: "Đăng ký lô", mau: "bg-success" },
    SUA_LO: { ten: "Sửa lô", mau: "bg-warning text-dark" },
    THEM_CHUNG_NHAN: { ten: "Thêm chứng nhận", mau: "bg-success" },
    XOA_CHUNG_NHAN: { ten: "Xoá chứng nhận", mau: "bg-danger" }
};

var TEN_TRUONG = {
    BiKhoa: "Bị khoá", VaiTro: "Vai trò", HoTen: "Họ tên",
    Ma: "Mã", Ten: "Tên", NhomSanPham: "Nhóm", DonViTinh: "Đơn vị tính", SoNgayBaoQuan: "Số ngày bảo quản",
    ChuTrangTraiId: "Mã chủ trang trại", DiaChi: "Địa chỉ", Tinh: "Tỉnh/thành", DienTichHa: "Diện tích (ha)",
    TaiKhoanQuanLyId: "Mã tài khoản quản lý", SoDienThoai: "Số điện thoại", NguoiLienHe: "Người liên hệ",
    TrangTraiId: "Mã trang trại", SanPhamId: "Mã sản phẩm", NgayThuHoach: "Ngày thu hoạch", HanSuDung: "Hạn sử dụng",
    SoLuong: "Số lượng", GhiChu: "Ghi chú", LoNongSanId: "Mã lô", Loai: "Loại", SoHieu: "Số hiệu", NoiCap: "Nơi cấp", NgayCap: "Ngày cấp"
};

app.controller("NhatKyCtrl", function ($scope, $http, $location) {
    $scope.tenBang = TEN_BANG;
    $scope.hanhDong = HANH_DONG;

        $scope.timKiem = {
        hanhDong: null,
        bang: $location.search().bang || null,
        id: $location.search().id || ""
    };

    $scope.taiTrang = function (trang) {
        var thamSo = {
            trang: trang,
            soDong: 20,
            nguoiThaoTac: $scope.timKiem.nguoi || null,
            hanhDong: $scope.timKiem.hanhDong,
            tuNgay: $scope.timKiem.tuNgay,       // AngularJS tự đổi ngày Việt Nam sang giờ UTC
            denNgay: $scope.timKiem.denNgay,
            tenBang: $scope.timKiem.bang,
            idBanGhi: $scope.timKiem.id || null
        };
        $http.get(API_URL + "nhat-ky", { params: thamSo })
            .then(function (res) { $scope.kq = res.data; })
            .catch(function (res) { $scope.loi = docLoi(res); });
    };

    $scope.boLoc = function () {
        $scope.timKiem = { hanhDong: null, bang: null };
        $scope.taiTrang(1);
    };

    // {"Ten":"Hành lá","SoNgayBaoQuan":5}  →  "Tên: Hành lá, Số ngày bảo quản: 5"
    $scope.docGiaTri = function (json) {
        if (!json) return "";
        var duLieu = JSON.parse(json);
        return Object.keys(duLieu).map(function (truong) {
            var giaTri = duLieu[truong];
            if (giaTri === true) giaTri = "Có";
            if (giaTri === false) giaTri = "Không";
            if (giaTri === null) giaTri = "(trống)";
            if (truong === "VaiTro") giaTri = TEN_VAI_TRO[giaTri];
            return (TEN_TRUONG[truong] || truong) + ": " + giaTri;
        }).join(", ");
    };

    $scope.taiTrang(1);
});