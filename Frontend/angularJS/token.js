var dangXinTokenMoi = false;

// Token hết hạn: dùng refreshToken xin token mới rồi tải lại trang
function xinTokenMoi() {
    if (dangXinTokenMoi) return;   // đang xin rồi thì thôi
    dangXinTokenMoi = true;

    fetch(API_URL + "xac-thuc/lam-moi-token", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ refreshToken: layPhien().refreshToken })
    }).then(function (res) {
        dangXinTokenMoi = false;
        if (!res.ok) {                             // refreshToken cũng hết hạn
            xoaPhien();
            window.location.href = "#!/dang-nhap";
            return;
        }
        res.json().then(function (phienMoi) {
            luuPhien(phienMoi);
            window.location.reload();
        });
    });
}

app.factory("GanToken", function ($q) {
    return {
        // Trước khi gọi API: gắn token
        request: function (config) {
            var phien = layPhien();
            if (phien) config.headers.Authorization = "Bearer " + phien.accessToken;
            return config;
        },
        // Khi API báo lỗi 401: token hết hạn
        responseError: function (res) {
            var laXacThuc = res.config.url.indexOf("xac-thuc") >= 0;   // đăng nhập sai cũng là 401, bỏ qua
            if (res.status === 401 && layPhien() && !laXacThuc) xinTokenMoi();
            return $q.reject(res);
        }
    };
});

app.config(function ($httpProvider) {
    $httpProvider.interceptors.push("GanToken");
});