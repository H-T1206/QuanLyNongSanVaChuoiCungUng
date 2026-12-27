// ---------- Phiên đăng nhập (tương đương cookie AgriSupply.DangNhap bên MVC) ----------
app.factory("XacThuc", function ($http, $q, API_URL) {
    var KHOA = "agri.phien";
    var phien = null;
    try { phien = JSON.parse(localStorage.getItem(KHOA)); } catch (e) { phien = null; }

    var dv = {
        phien: function () { return phien; },
        daDangNhap: function () { return !!phien; },

        // "ADMIN" hoặc "ADMIN,NONG_DAN"
        coVaiTro: function (danhSach) {
            return !!phien && danhSach.split(",").indexOf(phien.taiKhoan.vaiTro) >= 0;
        },

        luu: function (ketQua) {
            phien = ketQua;
            localStorage.setItem(KHOA, JSON.stringify(ketQua));
        },

        xoa: function () {
            phien = null;
            localStorage.removeItem(KHOA);
        },

        dangNhap: function (email, matKhau) {
            return $http.post(API_URL + "xac-thuc/dang-nhap", { email: email, matKhau: matKhau })
                .then(function (res) { dv.luu(res.data); return res.data; });
        },

        // Thu hồi refresh token ở API, dù lỗi vẫn xoá phiên ở trình duyệt
        dangXuat: function () {
            var refresh = phien && phien.refreshToken;
            var goi = refresh
                ? $http.post(API_URL + "xac-thuc/dang-xuat", { refreshToken: refresh })
                : $q.resolve();
            return goi.catch(angular.noop).finally(dv.xoa);
        }
    };
    return dv;
});

// ---------- Gắn token + tự làm mới khi hết hạn (tương đương GanTokenHandler bên MVC) ----------
app.factory("GanTokenInterceptor", function ($q, $injector, $location, API_URL) {
    var dangLamMoi = null;   // nhiều request cùng gặp 401 thì chỉ làm mới 1 lần

    return {
        request: function (config) {
            var phien = $injector.get("XacThuc").phien();
            if (phien && config.url.indexOf(API_URL) === 0 && !config.khongGanToken) {
                config.headers.Authorization = "Bearer " + phien.accessToken;
            }
            return config;
        },

        responseError: function (res) {
            var XacThuc = $injector.get("XacThuc");
            var $http = $injector.get("$http");
            var phien = XacThuc.phien();

            // 401 lần đầu + có refresh token → làm mới rồi gửi lại đúng request đó
            if (res.status === 401 && phien && !res.config.daThuLai && !res.config.khongGanToken) {
                if (!dangLamMoi) {
                    dangLamMoi = $http.post(API_URL + "xac-thuc/lam-moi-token",
                            { refreshToken: phien.refreshToken }, { khongGanToken: true })
                        .then(function (r) { XacThuc.luu(r.data); })
                        .finally(function () { dangLamMoi = null; });
                }
                var lamMoi = dangLamMoi;
                return lamMoi.then(function () {
                    res.config.daThuLai = true;
                    res.config.headers.Authorization = "Bearer " + XacThuc.phien().accessToken;
                    return $http(res.config);
                }, function () {
                    XacThuc.xoa();
                    $location.path("/dang-nhap");
                    return $q.reject(res);
                });
            }
            return $q.reject(res);
        }
    };
});

// ---------- Đọc lỗi ProblemDetails (tương đương ApiClient.GuiAsync bên MVC) ----------
app.factory("DocLoi", function () {
    return function (res) {
        if (!res || res.status <= 0) return { thongBao: "Không kết nối được tới máy chủ API. Kiểm tra API đã chạy chưa.", truong: {} };
        if (res.status === 403 && !(res.data && res.data.title)) return { thongBao: "Bạn không có quyền thực hiện thao tác này", truong: {} };
        if (res.status === 429) return { thongBao: "Bạn thao tác quá nhanh, vui lòng thử lại sau 1 phút", truong: {} };
        var d = res.data || {};

        // 400 do sai dữ liệu: API trả errors = { Email: ["..."], MatKhau: ["..."] } → gộp thành một câu
        if (d.errors) {
            var dong = [];
            angular.forEach(d.errors, function (dsLoi) { dong = dong.concat(dsLoi); });
            return { thongBao: dong.join(". "), truong: d.errors };
        }
        return { thongBao: d.title || "Đã xảy ra lỗi", truong: {} };
    };
});

// ---------- Thông báo mang sang trang kế tiếp (tương đương TempData bên MVC) ----------
app.factory("ThongBao", function () {
    var noiDung = null;
    return {
        dat: function (chu) { noiDung = chu; },
        lay: function () { var chu = noiDung; noiDung = null; return chu; }   // đọc xong thì xoá
    };
});
