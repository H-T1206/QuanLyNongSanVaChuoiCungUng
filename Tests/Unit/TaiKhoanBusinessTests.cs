using BLL;
using BLL.Interfaces;
using DAL;
using Model;
using Moq;

namespace Tests.Unit
{
    public class TaiKhoanBusinessTests
    {
        private const int IdAdmin = 1;

        private readonly Mock<ITaiKhoanRepository> _taiKhoanRepo = new();
        private readonly Mock<ITokenLamMoiRepository> _tokenRepo = new();
        private readonly Mock<IMatKhauBusiness> _matKhau = new();
        private readonly Mock<INhatKyBusiness> _nhatKy = new();
        private readonly Mock<INguoiDungHienTai> _nguoiDung = new();
        private readonly TaiKhoanBusiness _business;

        public TaiKhoanBusinessTests()
        {
            _nguoiDung.Setup(n => n.Id).Returns(IdAdmin);   // giả lập: Admin Id 1 đang thao tác
            _business = new TaiKhoanBusiness(_taiKhoanRepo.Object, _tokenRepo.Object,
                _matKhau.Object, _nhatKy.Object, _nguoiDung.Object);
        }

        private static TaiKhoan TaoDaiLy(bool biKhoa = false) => new()
        {
            Id = 3,
            Email = "daily1@test.vn",
            HoTen = "Đại lý 1",
            VaiTroId = 3,
            MaVaiTro = "DAI_LY",
            BiKhoa = biKhoa,
            MatKhauBam = "bam"
        };

        [Fact]
        public async Task Tao_EmailDaTonTai_BaoLoi409VaKhongGuiEmail()
        {
            _taiKhoanRepo.Setup(r => r.EmailDaTonTaiAsync("daily1@test.vn")).ReturnsAsync(true);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.TaoAsync(
                new TaoTaiKhoanRequest { Email = "DAILY1@test.vn", HoTen = "Đại lý 1", VaiTro = "DAI_LY" }));

            Assert.Equal(409, loi.MaTrangThai);
            _taiKhoanRepo.Verify(r => r.ThemAsync(It.IsAny<TaiKhoan>()), Times.Never);
            _matKhau.Verify(m => m.GuiMaDatMatKhauAsync(It.IsAny<TaiKhoan>(), It.IsAny<bool>()), Times.Never);
        }

        [Fact]
        public async Task Tao_HopLe_KhongCoMatKhauGhiNhatKyVaGuiEmailKichHoat()
        {
            TaiKhoan? daLuu = null;
            _taiKhoanRepo.Setup(r => r.ThemAsync(It.IsAny<TaiKhoan>()))
                         .Callback<TaiKhoan>(t => daLuu = t)
                         .ReturnsAsync(3);

            var ketQua = await _business.TaoAsync(
                new TaoTaiKhoanRequest { Email = "daily1@test.vn", HoTen = "Đại lý 1", VaiTro = "DAI_LY" });

            Assert.Equal(3, ketQua.Id);
            Assert.False(ketQua.DaDatMatKhau);
            Assert.Null(daLuu!.MatKhauBam);                    // Admin không đặt mật khẩu hộ
            Assert.Equal((byte)3, daLuu.VaiTroId);             // DAI_LY → Id 3
            Assert.Equal(IdAdmin, daLuu.NguoiTao);
            _nhatKy.Verify(n => n.GhiAsync("TAO_TAI_KHOAN", "TaiKhoan", "3",
                It.IsAny<object?>(), It.IsAny<object?>()), Times.Once);
            _matKhau.Verify(m => m.GuiMaDatMatKhauAsync(It.Is<TaiKhoan>(t => t.Id == 3), true), Times.Once);
        }

        [Fact]
        public async Task Khoa_ChinhMinh_BaoLoi400()
        {
            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.KhoaAsync(IdAdmin));

            Assert.Equal(400, loi.MaTrangThai);
            _taiKhoanRepo.Verify(r => r.CapNhatKhoaAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task Khoa_TaiKhoanKhac_CapNhatThuHoiTokenVaGhiNhatKy()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoIdAsync(3)).ReturnsAsync(TaoDaiLy());

            await _business.KhoaAsync(3);

            _taiKhoanRepo.Verify(r => r.CapNhatKhoaAsync(3, true, IdAdmin), Times.Once);
            _tokenRepo.Verify(r => r.ThuHoiTatCaAsync(3), Times.Once);
            _nhatKy.Verify(n => n.GhiAsync("KHOA_TAI_KHOAN", "TaiKhoan", "3",
                It.IsAny<object?>(), It.IsAny<object?>()), Times.Once);
        }

        [Fact]
        public async Task Khoa_DaKhoaRoi_KhongLamGiThem()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoIdAsync(3)).ReturnsAsync(TaoDaiLy(biKhoa: true));

            await _business.KhoaAsync(3);

            _taiKhoanRepo.Verify(r => r.CapNhatKhoaAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<int>()), Times.Never);
            _nhatKy.Verify(n => n.GhiAsync(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<object?>(), It.IsAny<object?>()), Times.Never);
        }

        [Fact]
        public async Task DoiVaiTro_HopLe_CapNhatVaiTroVaThuHoiToken()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoIdAsync(3)).ReturnsAsync(TaoDaiLy());

            await _business.DoiVaiTroAsync(3, new DoiVaiTroRequest { VaiTro = "SIEU_THI" });

            _taiKhoanRepo.Verify(r => r.CapNhatVaiTroAsync(3, (byte)4, IdAdmin), Times.Once);   // SIEU_THI → Id 4
            _tokenRepo.Verify(r => r.ThuHoiTatCaAsync(3), Times.Once);
        }

        [Fact]
        public async Task DoiVaiTro_DangQuanLyDaiLy_BaoLoi409VaKhongDoi()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoIdAsync(3)).ReturnsAsync(TaoDaiLy());
            _taiKhoanRepo.Setup(r => r.DangDuocGanAsync(3)).ReturnsAsync(true);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => _business.DoiVaiTroAsync(3, new DoiVaiTroRequest { VaiTro = "NONG_DAN" }));

            Assert.Equal(409, loi.MaTrangThai);
            _taiKhoanRepo.Verify(r => r.CapNhatVaiTroAsync(It.IsAny<int>(), It.IsAny<byte>(), It.IsAny<int>()), Times.Never);
        }
    }
}