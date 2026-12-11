/* =====================================================================
   AgriSupplyChain - Hệ thống quản lý nông sản và chuỗi cung ứng
   Script tạo CSDL: 18 bảng (8 bảng chính theo đề + 10 bảng bổ sung)
   Tên bảng, tên cột bằng tiếng Việt không dấu; tên gốc trong đề ghi
   trong ngoặc ở chú thích mỗi bảng.
   SQL Server 2019 trở lên. Mở file trong SSMS và chạy toàn bộ (F5).

   Thứ tự:
     Phần 1. Tạo CSDL
     Phần 2. Tạo bảng (chỉ khai báo cột)
     Phần 3. Khoá chính (PK)
     Phần 4. Ràng buộc duy nhất (UQ)
     Phần 5. Giá trị mặc định (DF)
     Phần 6. Ràng buộc kiểm tra (CK)
     Phần 7. Khoá ngoại (FK)
     Phần 8. Chỉ mục (index)
     Phần 9. Dữ liệu khởi tạo
   ===================================================================== */

/* =====================================================================
   PHẦN 1. TẠO CSDL
   ===================================================================== */
IF DB_ID(N'AgriSupplyChain') IS NULL
    CREATE DATABASE AgriSupplyChain;
GO
USE AgriSupplyChain;
GO

/* =====================================================================
   PHẦN 2. TẠO BẢNG
   ===================================================================== */

-- Vai trò (đề: roles)
CREATE TABLE VaiTro (
    Id                TINYINT               NOT NULL, -- 1 Admin, 2 Nông dân, 3 Đại lý, 4 Siêu thị
    Ma                VARCHAR(20)           NOT NULL, -- ADMIN, NONG_DAN, DAI_LY, SIEU_THI
    Ten               NVARCHAR(50)          NOT NULL  -- Tên hiển thị
);

-- Tài khoản người dùng (users)
CREATE TABLE TaiKhoan (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    Email             VARCHAR(255)          NOT NULL, -- Email đăng nhập
    MatKhauBam        VARCHAR(255)          NULL,     -- Mật khẩu đã băm; NULL khi Admin vừa tạo, chờ người dùng tự đặt
    HoTen             NVARCHAR(150)         NOT NULL, -- Họ tên
    SoDienThoai       VARCHAR(20)           NULL,     -- Số điện thoại
    VaiTroId          TINYINT               NOT NULL, -- Vai trò
    BiKhoa            BIT                   NOT NULL, -- Bị khoá hay không
    LanDangNhapCuoi   DATETIME2             NULL,     -- Lần đăng nhập gần nhất
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Refresh token, lưu dạng băm (refresh_tokens)
CREATE TABLE TokenLamMoi (
    Id                BIGINT IDENTITY(1,1)  NOT NULL, -- Khoá chính tự tăng
    TaiKhoanId        INT                   NOT NULL, -- Chủ token
    TokenBam          VARCHAR(128)          NOT NULL, -- SHA-256 của token, không lưu token gốc
    HetHanLuc         DATETIME2             NOT NULL, -- Hết hạn sau 7 ngày
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    ThuHoiLuc         DATETIME2             NULL,     -- Thời điểm thu hồi (đăng xuất, khoá tài khoản, đổi token)
    TokenThayThe      VARCHAR(128)          NULL      -- Token mới thay thế
);

-- Đại lý (distributors)
CREATE TABLE DaiLy (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    Ma                VARCHAR(20)           NOT NULL, -- Mã đại lý, vd DL-0001
    Ten               NVARCHAR(200)         NOT NULL, -- Tên đại lý
    TaiKhoanQuanLyId  INT                   NULL,     -- Tài khoản quản lý (vai trò Đại lý)
    DiaChi            NVARCHAR(300)         NULL,     -- Địa chỉ
    SoDienThoai       VARCHAR(20)           NULL,     -- Số điện thoại
    NguoiLienHe       NVARCHAR(150)         NULL,     -- Người liên hệ
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Siêu thị (retailers)
CREATE TABLE SieuThi (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    Ma                VARCHAR(20)           NOT NULL, -- Mã siêu thị, vd ST-0001
    Ten               NVARCHAR(200)         NOT NULL, -- Tên siêu thị
    TaiKhoanQuanLyId  INT                   NULL,     -- Tài khoản quản lý (vai trò Siêu thị)
    DiaChi            NVARCHAR(300)         NULL,     -- Địa chỉ
    SoDienThoai       VARCHAR(20)           NULL,     -- Số điện thoại
    NguoiLienHe       NVARCHAR(150)         NULL,     -- Người liên hệ
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Trang trại (farms)
CREATE TABLE TrangTrai (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    Ma                VARCHAR(20)           NOT NULL, -- Mã trang trại, vd TT-0001
    Ten               NVARCHAR(200)         NOT NULL, -- Tên trang trại
    ChuTrangTraiId    INT                   NOT NULL, -- Nông dân chủ trang trại
    DiaChi            NVARCHAR(300)         NULL,     -- Địa chỉ
    Tinh              NVARCHAR(100)         NULL,     -- Tỉnh/thành
    DienTichHa        DECIMAL(10,2)         NULL,     -- Diện tích (ha)
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Sản phẩm, tức loại nông sản (products)
CREATE TABLE SanPham (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    Ma                VARCHAR(20)           NOT NULL, -- Mã sản phẩm, vd SP-0001
    Ten               NVARCHAR(150)         NOT NULL, -- Tên sản phẩm
    NhomSanPham       NVARCHAR(50)          NULL,     -- Nhóm: Rau, Củ, Quả, Hạt...
    DonViTinh         NVARCHAR(20)          NOT NULL, -- Đơn vị tính
    SoNgayBaoQuan     INT                   NOT NULL, -- Thời hạn bảo quản (ngày), dùng tính hạn sử dụng
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Kho trung gian (warehouses)
CREATE TABLE KhoTrungGian (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    Ma                VARCHAR(20)           NOT NULL, -- Mã kho, vd KHO-0001
    Ten               NVARCHAR(200)         NOT NULL, -- Tên kho
    DaiLyId           INT                   NOT NULL, -- Đại lý sở hữu
    DiaChi            NVARCHAR(300)         NULL,     -- Địa chỉ
    SucChuaKg         DECIMAL(12,2)         NULL,     -- Sức chứa (kg)
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Lô nông sản (batches)
CREATE TABLE LoNongSan (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    Ma                VARCHAR(20)           NOT NULL, -- Mã lô LOT-YYYY-NNNNN, không đổi sau khi tạo
    TrangTraiId       INT                   NOT NULL, -- Trang trại
    SanPhamId         INT                   NOT NULL, -- Sản phẩm
    NgayThuHoach      DATE                  NOT NULL, -- Ngày thu hoạch
    SoLuong           DECIMAL(12,2)         NOT NULL, -- Số lượng thu hoạch
    HanSuDung         DATE                  NOT NULL, -- = NgayThuHoach + SoNgayBaoQuan, tính lúc đăng ký
    TrangThai         VARCHAR(20)           NOT NULL, -- Trạng thái lô
    GhiChu            NVARCHAR(500)         NULL,     -- Ghi chú
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Giấy chứng nhận của lô (certificates)
CREATE TABLE GiayChungNhan (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    LoNongSanId       INT                   NOT NULL, -- Lô
    Loai              NVARCHAR(50)          NOT NULL, -- VietGAP, Hữu cơ, GlobalGAP...
    SoHieu            NVARCHAR(50)          NULL,     -- Số hiệu chứng nhận
    NoiCap            NVARCHAR(200)         NULL,     -- Nơi cấp
    NgayCap           DATE                  NULL,     -- Ngày cấp
    DuongDanFile      NVARCHAR(500)         NOT NULL, -- Đường dẫn file (PDF/JPG/PNG <= 5 MB)
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Biên bản kiểm định (inspections)
CREATE TABLE BienBanKiemDinh (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    LoNongSanId       INT                   NOT NULL, -- Lô được kiểm định
    NguoiLapId        INT                   NOT NULL, -- Người lập (Admin)
    NgayKiemDinh      DATETIME2             NOT NULL, -- Ngày kiểm định
    KetQuaTieuChi     NVARCHAR(MAX)         NOT NULL, -- Kết quả từng tiêu chí (JSON)
    KetQua            VARCHAR(10)           NOT NULL, -- DAT / KHONG_DAT
    KetLuan           NVARCHAR(1000)        NULL,     -- Kết luận
    PhienBan          INT                   NOT NULL, -- Phiên bản biên bản
    LaMoiNhat         BIT                   NOT NULL, -- Phiên bản mới nhất
    MaBamNoiDung      VARCHAR(128)          NULL,     -- SHA-256 nội dung biên bản
    ChuKySo           VARCHAR(MAX)          NULL,     -- Chữ ký số RSA (Base64)
    NgayKy            DATETIME2             NULL,     -- Thời điểm ký
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Chuyến hàng (shipments)
CREATE TABLE ChuyenHang (
    Id                INT IDENTITY(1,1)     NOT NULL, -- Khoá chính tự tăng
    Ma                VARCHAR(20)           NOT NULL, -- Mã chuyến, vd CH-0001
    KhoDiId           INT                   NOT NULL, -- Kho đi
    SieuThiId         INT                   NOT NULL, -- Siêu thị nhận
    PhuongTien        NVARCHAR(100)         NULL,     -- Phương tiện
    NgayDi            DATETIME2             NULL,     -- Ngày đi
    NgayDen           DATETIME2             NULL,     -- Ngày đến (siêu thị xác nhận)
    TrangThai         VARCHAR(20)           NOT NULL, -- Trạng thái chuyến
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NguoiTao          INT                   NULL,     -- Người tạo
    NgayCapNhat       DATETIME2             NULL,     -- Ngày cập nhật
    NguoiCapNhat      INT                   NULL,     -- Người cập nhật
    DaXoa             BIT                   NOT NULL  -- Xoá mềm
);

-- Chi tiết chuyến hàng, các lô trong một chuyến (shipment_items)
CREATE TABLE ChiTietChuyenHang (
    ChuyenHangId      INT                   NOT NULL, -- Chuyến hàng
    LoNongSanId       INT                   NOT NULL, -- Lô
    SoLuong           DECIMAL(12,2)         NOT NULL  -- Số lượng chở
);

-- Phiếu nhập/xuất kho (stock_movements)
CREATE TABLE PhieuKho (
    Id                BIGINT IDENTITY(1,1)  NOT NULL, -- Khoá chính tự tăng
    LoNongSanId       INT                   NOT NULL, -- Lô
    KhoId             INT                   NOT NULL, -- Kho
    Loai              VARCHAR(4)            NOT NULL, -- NHAP = nhập, XUAT = xuất
    SoLuong           DECIMAL(12,2)         NOT NULL, -- Số lượng
    ChuyenHangId      INT                   NULL,     -- Chuyến hàng (phiếu xuất sinh ra khi tạo chuyến)
    ThoiGian          DATETIME2             NOT NULL, -- Thời gian nhập/xuất
    NguoiTao          INT                   NULL,     -- Người tạo phiếu
    GhiChu            NVARCHAR(300)         NULL      -- Ghi chú
);

-- Sự kiện truy xuất, tức hành trình lô (trace_events)
CREATE TABLE SuKienTruyXuat (
    Id                BIGINT IDENTITY(1,1)  NOT NULL, -- Khoá chính tự tăng
    LoNongSanId       INT                   NOT NULL, -- Lô
    LoaiSuKien        VARCHAR(30)           NOT NULL, -- DANG_KY, KIEM_DINH, NHAP_KHO, XUAT_KHO, VAN_CHUYEN, DA_GIAO, BI_KHOA, HET_HAN
    ThoiGian          DATETIME2             NOT NULL, -- Thời gian
    NguoiThucHienId   INT                   NULL,     -- Người thực hiện; NULL nếu do Bộ hẹn giờ
    DiaDiem           NVARCHAR(300)         NULL,     -- Địa điểm
    MoTa              NVARCHAR(500)         NULL,     -- Mô tả
    BangGoc           VARCHAR(50)           NULL,     -- Bảng gốc của sự kiện
    IdBanGhiGoc       BIGINT                NULL      -- Mã bản ghi gốc
);

-- Lượt quét QR (scan_logs)
CREATE TABLE LuotQuet (
    Id                BIGINT IDENTITY(1,1)  NOT NULL, -- Khoá chính tự tăng
    LoNongSanId       INT                   NULL,     -- Lô; NULL nếu quét mã không tồn tại
    MaLo              VARCHAR(20)           NOT NULL, -- Mã lô được quét
    ThoiGianQuet      DATETIME2             NOT NULL, -- Thời gian quét
    DiaChiIP          VARCHAR(45)           NULL,     -- Địa chỉ IP
    ThietBi           NVARCHAR(500)         NULL      -- Thiết bị, trình duyệt
);

-- Nhật ký thao tác, audit log (audit_logs)
CREATE TABLE NhatKyHeThong (
    Id                BIGINT IDENTITY(1,1)  NOT NULL, -- Khoá chính tự tăng
    TaiKhoanId        INT                   NULL,     -- Người thao tác
    HanhDong          VARCHAR(30)           NOT NULL, -- THEM, SUA, XOA, DANG_NHAP, KHOA_TAI_KHOAN...
    TenBang           VARCHAR(50)           NULL,     -- Bảng bị tác động
    IdBanGhi          VARCHAR(50)           NULL,     -- Mã bản ghi
    GiaTriCu          NVARCHAR(MAX)         NULL,     -- Giá trị trước (JSON)
    GiaTriMoi         NVARCHAR(MAX)         NULL,     -- Giá trị sau (JSON)
    DiaChiIP          VARCHAR(45)           NULL,     -- Địa chỉ IP
    NgayTao           DATETIME2             NOT NULL  -- Thời gian
);

-- Thông báo (notifications)
CREATE TABLE ThongBao (
    Id                BIGINT IDENTITY(1,1)  NOT NULL, -- Khoá chính tự tăng
    TaiKhoanId        INT                   NOT NULL, -- Người nhận
    LoNongSanId       INT                   NULL,     -- Lô liên quan
    TieuDe            NVARCHAR(200)         NOT NULL, -- Tiêu đề
    NoiDung           NVARCHAR(1000)        NOT NULL, -- Nội dung
    DaDoc             BIT                   NOT NULL, -- Đã đọc
    DaGuiEmail        BIT                   NOT NULL, -- Đã gửi email
    NgayTao           DATETIME2             NOT NULL, -- Ngày tạo
    NgayDoc           DATETIME2             NULL      -- Thời điểm đọc
);
GO

/* =====================================================================
   PHẦN 3. KHOÁ CHÍNH (PK)
   ===================================================================== */
ALTER TABLE VaiTro             ADD CONSTRAINT PK_VaiTro                PRIMARY KEY (Id);
ALTER TABLE TaiKhoan           ADD CONSTRAINT PK_TaiKhoan              PRIMARY KEY (Id);
ALTER TABLE TokenLamMoi        ADD CONSTRAINT PK_TokenLamMoi           PRIMARY KEY (Id);
ALTER TABLE DaiLy              ADD CONSTRAINT PK_DaiLy                 PRIMARY KEY (Id);
ALTER TABLE SieuThi            ADD CONSTRAINT PK_SieuThi               PRIMARY KEY (Id);
ALTER TABLE TrangTrai          ADD CONSTRAINT PK_TrangTrai             PRIMARY KEY (Id);
ALTER TABLE SanPham            ADD CONSTRAINT PK_SanPham               PRIMARY KEY (Id);
ALTER TABLE KhoTrungGian       ADD CONSTRAINT PK_KhoTrungGian          PRIMARY KEY (Id);
ALTER TABLE LoNongSan          ADD CONSTRAINT PK_LoNongSan             PRIMARY KEY (Id);
ALTER TABLE GiayChungNhan      ADD CONSTRAINT PK_GiayChungNhan         PRIMARY KEY (Id);
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT PK_BienBanKiemDinh       PRIMARY KEY (Id);
ALTER TABLE ChuyenHang         ADD CONSTRAINT PK_ChuyenHang            PRIMARY KEY (Id);
ALTER TABLE ChiTietChuyenHang  ADD CONSTRAINT PK_ChiTietChuyenHang     PRIMARY KEY (ChuyenHangId, LoNongSanId);
ALTER TABLE PhieuKho           ADD CONSTRAINT PK_PhieuKho              PRIMARY KEY (Id);
ALTER TABLE SuKienTruyXuat     ADD CONSTRAINT PK_SuKienTruyXuat        PRIMARY KEY (Id);
ALTER TABLE LuotQuet           ADD CONSTRAINT PK_LuotQuet              PRIMARY KEY (Id);
ALTER TABLE NhatKyHeThong      ADD CONSTRAINT PK_NhatKyHeThong         PRIMARY KEY (Id);
ALTER TABLE ThongBao           ADD CONSTRAINT PK_ThongBao              PRIMARY KEY (Id);
GO

/* =====================================================================
   PHẦN 4. RÀNG BUỘC DUY NHẤT (UQ)
   ===================================================================== */
ALTER TABLE VaiTro             ADD CONSTRAINT UQ_VaiTro_Ma                       UNIQUE (Ma);
ALTER TABLE TaiKhoan           ADD CONSTRAINT UQ_TaiKhoan_Email                  UNIQUE (Email);
ALTER TABLE TokenLamMoi        ADD CONSTRAINT UQ_TokenLamMoi_TokenBam            UNIQUE (TokenBam);
ALTER TABLE DaiLy              ADD CONSTRAINT UQ_DaiLy_Ma                        UNIQUE (Ma);
ALTER TABLE SieuThi            ADD CONSTRAINT UQ_SieuThi_Ma                      UNIQUE (Ma);
ALTER TABLE TrangTrai          ADD CONSTRAINT UQ_TrangTrai_Ma                    UNIQUE (Ma);
ALTER TABLE SanPham            ADD CONSTRAINT UQ_SanPham_Ma                      UNIQUE (Ma);
ALTER TABLE KhoTrungGian       ADD CONSTRAINT UQ_KhoTrungGian_Ma                 UNIQUE (Ma);
ALTER TABLE LoNongSan          ADD CONSTRAINT UQ_LoNongSan_Ma                    UNIQUE (Ma);
ALTER TABLE ChuyenHang         ADD CONSTRAINT UQ_ChuyenHang_Ma                   UNIQUE (Ma);
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT UQ_BienBanKiemDinh_LoNongSanId     UNIQUE (LoNongSanId, PhienBan);
GO

/* =====================================================================
   PHẦN 5. GIÁ TRỊ MẶC ĐỊNH (DF)
   ===================================================================== */
ALTER TABLE TaiKhoan           ADD CONSTRAINT DF_TaiKhoan_NgayTao                DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE TaiKhoan           ADD CONSTRAINT DF_TaiKhoan_DaXoa                  DEFAULT 0                  FOR DaXoa;
ALTER TABLE TokenLamMoi        ADD CONSTRAINT DF_TokenLamMoi_NgayTao             DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE DaiLy              ADD CONSTRAINT DF_DaiLy_NgayTao                   DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE DaiLy              ADD CONSTRAINT DF_DaiLy_DaXoa                     DEFAULT 0                  FOR DaXoa;
ALTER TABLE SieuThi            ADD CONSTRAINT DF_SieuThi_NgayTao                 DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE SieuThi            ADD CONSTRAINT DF_SieuThi_DaXoa                   DEFAULT 0                  FOR DaXoa;
ALTER TABLE TrangTrai          ADD CONSTRAINT DF_TrangTrai_NgayTao               DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE TrangTrai          ADD CONSTRAINT DF_TrangTrai_DaXoa                 DEFAULT 0                  FOR DaXoa;
ALTER TABLE SanPham            ADD CONSTRAINT DF_SanPham_NgayTao                 DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE SanPham            ADD CONSTRAINT DF_SanPham_DaXoa                   DEFAULT 0                  FOR DaXoa;
ALTER TABLE KhoTrungGian       ADD CONSTRAINT DF_KhoTrungGian_NgayTao            DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE KhoTrungGian       ADD CONSTRAINT DF_KhoTrungGian_DaXoa              DEFAULT 0                  FOR DaXoa;
ALTER TABLE LoNongSan          ADD CONSTRAINT DF_LoNongSan_NgayTao               DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE LoNongSan          ADD CONSTRAINT DF_LoNongSan_DaXoa                 DEFAULT 0                  FOR DaXoa;
ALTER TABLE GiayChungNhan      ADD CONSTRAINT DF_GiayChungNhan_NgayTao           DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE GiayChungNhan      ADD CONSTRAINT DF_GiayChungNhan_DaXoa             DEFAULT 0                  FOR DaXoa;
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT DF_BienBanKiemDinh_NgayTao         DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT DF_BienBanKiemDinh_DaXoa           DEFAULT 0                  FOR DaXoa;
ALTER TABLE ChuyenHang         ADD CONSTRAINT DF_ChuyenHang_NgayTao              DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE ChuyenHang         ADD CONSTRAINT DF_ChuyenHang_DaXoa                DEFAULT 0                  FOR DaXoa;
ALTER TABLE PhieuKho           ADD CONSTRAINT DF_PhieuKho_ThoiGian               DEFAULT SYSUTCDATETIME()   FOR ThoiGian;
ALTER TABLE SuKienTruyXuat     ADD CONSTRAINT DF_SuKienTruyXuat_ThoiGian         DEFAULT SYSUTCDATETIME()   FOR ThoiGian;
ALTER TABLE LuotQuet           ADD CONSTRAINT DF_LuotQuet_ThoiGianQuet           DEFAULT SYSUTCDATETIME()   FOR ThoiGianQuet;
ALTER TABLE NhatKyHeThong      ADD CONSTRAINT DF_NhatKyHeThong_NgayTao           DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE ThongBao           ADD CONSTRAINT DF_ThongBao_NgayTao                DEFAULT SYSUTCDATETIME()   FOR NgayTao;
ALTER TABLE TaiKhoan           ADD CONSTRAINT DF_TaiKhoan_BiKhoa                 DEFAULT 0                  FOR BiKhoa;
ALTER TABLE SanPham            ADD CONSTRAINT DF_SanPham_DonViTinh               DEFAULT N'kg'              FOR DonViTinh;
ALTER TABLE LoNongSan          ADD CONSTRAINT DF_LoNongSan_TrangThai             DEFAULT 'DA_DANG_KY'       FOR TrangThai;
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT DF_BienBanKiemDinh_PhienBan        DEFAULT 1                  FOR PhienBan;
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT DF_BienBanKiemDinh_LaMoiNhat       DEFAULT 1                  FOR LaMoiNhat;
ALTER TABLE ChuyenHang         ADD CONSTRAINT DF_ChuyenHang_TrangThai            DEFAULT 'CHO_LAY_HANG'     FOR TrangThai;
ALTER TABLE ThongBao           ADD CONSTRAINT DF_ThongBao_DaDoc                  DEFAULT 0                  FOR DaDoc;
ALTER TABLE ThongBao           ADD CONSTRAINT DF_ThongBao_DaGuiEmail             DEFAULT 0                  FOR DaGuiEmail;
GO

/* =====================================================================
   PHẦN 6. RÀNG BUỘC KIỂM TRA (CK)
   ===================================================================== */
ALTER TABLE TrangTrai          ADD CONSTRAINT CK_TrangTrai_DienTichHa            CHECK (DienTichHa IS NULL OR DienTichHa > 0);
ALTER TABLE SanPham            ADD CONSTRAINT CK_SanPham_SoNgayBaoQuan           CHECK (SoNgayBaoQuan > 0);
ALTER TABLE KhoTrungGian       ADD CONSTRAINT CK_KhoTrungGian_SucChuaKg          CHECK (SucChuaKg IS NULL OR SucChuaKg > 0);
ALTER TABLE LoNongSan          ADD CONSTRAINT CK_LoNongSan_SoLuong               CHECK (SoLuong > 0);
ALTER TABLE LoNongSan          ADD CONSTRAINT CK_LoNongSan_HanSuDung             CHECK (HanSuDung >= NgayThuHoach);
ALTER TABLE LoNongSan          ADD CONSTRAINT CK_LoNongSan_TrangThai             CHECK (TrangThai IN ('DA_DANG_KY','DA_KIEM_DINH','TRONG_KHO','DANG_VAN_CHUYEN','TAI_SIEU_THI','BI_KHOA','HET_HAN'));
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT CK_BienBanKiemDinh_KetQua          CHECK (KetQua IN ('DAT','KHONG_DAT'));
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT CK_BienBanKiemDinh_PhienBan        CHECK (PhienBan >= 1);
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT CK_BienBanKiemDinh_ChuKy           CHECK ((ChuKySo IS NULL AND NgayKy IS NULL) OR (ChuKySo IS NOT NULL AND NgayKy IS NOT NULL));
ALTER TABLE ChuyenHang         ADD CONSTRAINT CK_ChuyenHang_TrangThai            CHECK (TrangThai IN ('CHO_LAY_HANG','DANG_VAN_CHUYEN','DA_GIAO','DA_HUY'));
ALTER TABLE ChuyenHang         ADD CONSTRAINT CK_ChuyenHang_Ngay                 CHECK (NgayDen IS NULL OR NgayDi IS NULL OR NgayDen >= NgayDi);
ALTER TABLE ChiTietChuyenHang  ADD CONSTRAINT CK_ChiTietChuyenHang_SoLuong       CHECK (SoLuong > 0);
ALTER TABLE PhieuKho           ADD CONSTRAINT CK_PhieuKho_Loai                   CHECK (Loai IN ('NHAP','XUAT'));
ALTER TABLE PhieuKho           ADD CONSTRAINT CK_PhieuKho_SoLuong                CHECK (SoLuong > 0);
GO

/* =====================================================================
   PHẦN 7. KHOÁ NGOẠI (FK)
   ===================================================================== */
ALTER TABLE TaiKhoan           ADD CONSTRAINT FK_TaiKhoan_VaiTroId                 FOREIGN KEY (VaiTroId) REFERENCES VaiTro(Id);
ALTER TABLE TokenLamMoi        ADD CONSTRAINT FK_TokenLamMoi_TaiKhoanId            FOREIGN KEY (TaiKhoanId) REFERENCES TaiKhoan(Id);
ALTER TABLE DaiLy              ADD CONSTRAINT FK_DaiLy_TaiKhoanQuanLyId            FOREIGN KEY (TaiKhoanQuanLyId) REFERENCES TaiKhoan(Id);
ALTER TABLE SieuThi            ADD CONSTRAINT FK_SieuThi_TaiKhoanQuanLyId          FOREIGN KEY (TaiKhoanQuanLyId) REFERENCES TaiKhoan(Id);
ALTER TABLE TrangTrai          ADD CONSTRAINT FK_TrangTrai_ChuTrangTraiId          FOREIGN KEY (ChuTrangTraiId) REFERENCES TaiKhoan(Id);
ALTER TABLE KhoTrungGian       ADD CONSTRAINT FK_KhoTrungGian_DaiLyId              FOREIGN KEY (DaiLyId) REFERENCES DaiLy(Id);
ALTER TABLE LoNongSan          ADD CONSTRAINT FK_LoNongSan_TrangTraiId             FOREIGN KEY (TrangTraiId) REFERENCES TrangTrai(Id);
ALTER TABLE LoNongSan          ADD CONSTRAINT FK_LoNongSan_SanPhamId               FOREIGN KEY (SanPhamId) REFERENCES SanPham(Id);
ALTER TABLE GiayChungNhan      ADD CONSTRAINT FK_GiayChungNhan_LoNongSanId         FOREIGN KEY (LoNongSanId) REFERENCES LoNongSan(Id);
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT FK_BienBanKiemDinh_LoNongSanId       FOREIGN KEY (LoNongSanId) REFERENCES LoNongSan(Id);
ALTER TABLE BienBanKiemDinh    ADD CONSTRAINT FK_BienBanKiemDinh_NguoiLapId        FOREIGN KEY (NguoiLapId) REFERENCES TaiKhoan(Id);
ALTER TABLE ChuyenHang         ADD CONSTRAINT FK_ChuyenHang_KhoDiId                FOREIGN KEY (KhoDiId) REFERENCES KhoTrungGian(Id);
ALTER TABLE ChuyenHang         ADD CONSTRAINT FK_ChuyenHang_SieuThiId              FOREIGN KEY (SieuThiId) REFERENCES SieuThi(Id);
ALTER TABLE ChiTietChuyenHang  ADD CONSTRAINT FK_ChiTietChuyenHang_ChuyenHangId    FOREIGN KEY (ChuyenHangId) REFERENCES ChuyenHang(Id);
ALTER TABLE ChiTietChuyenHang  ADD CONSTRAINT FK_ChiTietChuyenHang_LoNongSanId     FOREIGN KEY (LoNongSanId) REFERENCES LoNongSan(Id);
ALTER TABLE PhieuKho           ADD CONSTRAINT FK_PhieuKho_LoNongSanId              FOREIGN KEY (LoNongSanId) REFERENCES LoNongSan(Id);
ALTER TABLE PhieuKho           ADD CONSTRAINT FK_PhieuKho_KhoId                    FOREIGN KEY (KhoId) REFERENCES KhoTrungGian(Id);
ALTER TABLE PhieuKho           ADD CONSTRAINT FK_PhieuKho_ChuyenHangId             FOREIGN KEY (ChuyenHangId) REFERENCES ChuyenHang(Id);
ALTER TABLE SuKienTruyXuat     ADD CONSTRAINT FK_SuKienTruyXuat_LoNongSanId        FOREIGN KEY (LoNongSanId) REFERENCES LoNongSan(Id);
ALTER TABLE SuKienTruyXuat     ADD CONSTRAINT FK_SuKienTruyXuat_NguoiThucHienId    FOREIGN KEY (NguoiThucHienId) REFERENCES TaiKhoan(Id);
ALTER TABLE LuotQuet           ADD CONSTRAINT FK_LuotQuet_LoNongSanId              FOREIGN KEY (LoNongSanId) REFERENCES LoNongSan(Id);
ALTER TABLE NhatKyHeThong      ADD CONSTRAINT FK_NhatKyHeThong_TaiKhoanId          FOREIGN KEY (TaiKhoanId) REFERENCES TaiKhoan(Id);
ALTER TABLE ThongBao           ADD CONSTRAINT FK_ThongBao_TaiKhoanId               FOREIGN KEY (TaiKhoanId) REFERENCES TaiKhoan(Id);
ALTER TABLE ThongBao           ADD CONSTRAINT FK_ThongBao_LoNongSanId              FOREIGN KEY (LoNongSanId) REFERENCES LoNongSan(Id);
GO

/* =====================================================================
   PHẦN 8. CHỈ MỤC (INDEX)
   ===================================================================== */
-- Mỗi tài khoản chỉ quản lý một đại lý / siêu thị (cho phép nhiều dòng NULL)
CREATE UNIQUE INDEX UX_DaiLy_TaiKhoanQuanLyId   ON DaiLy(TaiKhoanQuanLyId)   WHERE TaiKhoanQuanLyId IS NOT NULL;
CREATE UNIQUE INDEX UX_SieuThi_TaiKhoanQuanLyId ON SieuThi(TaiKhoanQuanLyId) WHERE TaiKhoanQuanLyId IS NOT NULL;
-- Mỗi lô chỉ có một phiên bản biên bản mới nhất
CREATE UNIQUE INDEX UX_BienBanKiemDinh_MoiNhat   ON BienBanKiemDinh(LoNongSanId) WHERE LaMoiNhat = 1;
-- Tăng tốc truy vấn theo khoá ngoại và lọc thường dùng
CREATE INDEX IX_TokenLamMoi_TaiKhoanId                ON TokenLamMoi(TaiKhoanId);
CREATE INDEX IX_TrangTrai_ChuTrangTraiId              ON TrangTrai(ChuTrangTraiId);
CREATE INDEX IX_KhoTrungGian_DaiLyId                  ON KhoTrungGian(DaiLyId);
CREATE INDEX IX_LoNongSan_TrangTraiId                 ON LoNongSan(TrangTraiId);
CREATE INDEX IX_LoNongSan_SanPhamId                   ON LoNongSan(SanPhamId);
CREATE INDEX IX_LoNongSan_TrangThai_HanSuDung         ON LoNongSan(TrangThai, HanSuDung);   -- job cảnh báo 06:00
CREATE INDEX IX_GiayChungNhan_LoNongSanId             ON GiayChungNhan(LoNongSanId);
CREATE INDEX IX_BienBanKiemDinh_LoNongSanId           ON BienBanKiemDinh(LoNongSanId);
CREATE INDEX IX_ChuyenHang_KhoDiId                    ON ChuyenHang(KhoDiId);
CREATE INDEX IX_ChuyenHang_SieuThiId                  ON ChuyenHang(SieuThiId);
CREATE INDEX IX_ChiTietChuyenHang_LoNongSanId         ON ChiTietChuyenHang(LoNongSanId);
CREATE INDEX IX_PhieuKho_KhoId_LoNongSanId            ON PhieuKho(KhoId, LoNongSanId);
CREATE INDEX IX_SuKienTruyXuat_LoNongSanId_ThoiGian   ON SuKienTruyXuat(LoNongSanId, ThoiGian);
CREATE INDEX IX_LuotQuet_LoNongSanId_ThoiGianQuet     ON LuotQuet(LoNongSanId, ThoiGianQuet);
CREATE INDEX IX_NhatKyHeThong_TenBang_IdBanGhi        ON NhatKyHeThong(TenBang, IdBanGhi);
CREATE INDEX IX_ThongBao_TaiKhoanId_DaDoc             ON ThongBao(TaiKhoanId, DaDoc);
GO

/* =====================================================================
   PHẦN 9. DỮ LIỆU KHỞI TẠO
   Tài khoản Admin đầu tiên do ứng dụng tạo khi khởi động (để mật khẩu
   được băm đúng thuật toán). Dữ liệu mẫu >= 2.000 bản ghi ở file 02.
   ===================================================================== */
INSERT INTO VaiTro (Id, Ma, Ten) VALUES
    (1, 'ADMIN',    N'Quản trị viên'),
    (2, 'NONG_DAN', N'Nông dân'),
    (3, 'DAI_LY',   N'Đại lý'),
    (4, 'SIEU_THI', N'Siêu thị');
GO