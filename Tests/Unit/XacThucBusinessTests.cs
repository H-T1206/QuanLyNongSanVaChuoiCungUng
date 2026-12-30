using BLL;
using BLL.Interfaces;
using DAL;
using Model;
using Moq;

namespace Tests.Unit
{
    public class XacThucBusinessTests
    {
        private readonly Mock<ITaiKhoanRepository> _taiKhoanRepo = new();
        private readonly Mock<ITokenLamMoiRepository> _tokenRepo = new();
        private readonly Mock<ITokenService> _tokenService = new();
        private readonly XacThucBusiness _business;
        private readonly Mock<INhatKyRepository> _nhatKyRepo = new();
        private readonly Mock<INguoiDungHienTai> _nguoiDung = new();

        public XacThucBusinessTests()
        {
            _tokenService.Setup(t => t.TaoRefreshToken()).Returns("refresh-goc");
            _tokenService.Setup(t => t.BamToken(It.IsAny<string>())).Returns<string>(s => "bam-" + s);
            _tokenService.Setup(t => t.TaoAccessToken(It.IsAny<TaiKhoan>()))
                         .Returns(("access-token", DateTime.UtcNow.AddMinutes(15)));
            _business = new XacThucBusiness(_taiKhoanRepo.Object, _tokenRepo.Object,
                                _tokenService.Object, new CauHinhJwt { RefreshTokenNgay = 7 },
                                _nhatKyRepo.Object, _nguoiDung.Object);
        }

        private static TaiKhoan TaoTaiKhoan(string matKhau, bool biKhoa = false) => new()
        {
            Id = 10,
            Email = "nongdan@test.vn",
            HoTen = "Nông dân A",
            VaiTroId = 2,
            MaVaiTro = "NONG_DAN",
            MatKhauBam = BCrypt.Net.BCrypt.HashPassword(matKhau),
            BiKhoa = biKhoa
        };

        [Fact]
        public async Task DangKy_EmailDaTonTai_BaoLoi409()
        {
            _taiKhoanRepo.Setup(r => r.EmailDaTonTaiAsync("a@test.vn")).ReturnsAsync(true);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.DangKyAsync(
                new DangKyRequest { Email = " A@test.vn ", MatKhau = "MatKhau123", HoTen = "A" }));

            Assert.Equal(409, loi.MaTrangThai);
            _taiKhoanRepo.Verify(r => r.ThemAsync(It.IsAny<TaiKhoan>()), Times.Never);
        }

        [Fact]
        public async Task DangKy_HopLe_LuuMatKhauDaBamVaVaiTroNongDan()
        {
            TaiKhoan? daLuu = null;
            _taiKhoanRepo.Setup(r => r.ThemAsync(It.IsAny<TaiKhoan>()))
                         .Callback<TaiKhoan>(t => daLuu = t)
                         .ReturnsAsync(15);

            var ketQua = await _business.DangKyAsync(
                new DangKyRequest { Email = "b@test.vn", MatKhau = "MatKhau123", HoTen = "B" });

            Assert.Equal(15, ketQua.Id);
            Assert.Equal("NONG_DAN", ketQua.VaiTro);
            Assert.NotNull(daLuu);
            Assert.Equal((byte)2, daLuu!.VaiTroId);
            Assert.NotEqual("MatKhau123", daLuu.MatKhauBam);
            Assert.True(BCrypt.Net.BCrypt.Verify("MatKhau123", daLuu.MatKhauBam));
        }

        [Fact]
        public async Task DangNhap_SaiMatKhau_BaoLoi401()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoEmailAsync("nongdan@test.vn")).ReturnsAsync(TaoTaiKhoan("DungMatKhau1"));

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.DangNhapAsync(
                new DangNhapRequest { Email = "nongdan@test.vn", MatKhau = "SaiMatKhau1" }));

            Assert.Equal(401, loi.MaTrangThai);
            _tokenRepo.Verify(r => r.ThemAsync(It.IsAny<TokenLamMoi>()), Times.Never);
        }

        [Fact]
        public async Task DangNhap_TaiKhoanBiKhoa_BaoLoi403()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoEmailAsync("nongdan@test.vn"))
                         .ReturnsAsync(TaoTaiKhoan("DungMatKhau1", biKhoa: true));

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.DangNhapAsync(
                new DangNhapRequest { Email = "nongdan@test.vn", MatKhau = "DungMatKhau1" }));

            Assert.Equal(403, loi.MaTrangThai);
        }

        [Fact]
        public async Task DangNhap_DungThongTin_TraTokenVaChiLuuBanBam()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoEmailAsync("nongdan@test.vn")).ReturnsAsync(TaoTaiKhoan("DungMatKhau1"));

            var ketQua = await _business.DangNhapAsync(
                new DangNhapRequest { Email = "nongdan@test.vn", MatKhau = "DungMatKhau1" });

            Assert.Equal("access-token", ketQua.AccessToken);
            Assert.Equal("refresh-goc", ketQua.RefreshToken);
            _tokenRepo.Verify(r => r.ThemAsync(It.Is<TokenLamMoi>(
                t => t.TokenBam == "bam-refresh-goc" && t.TaiKhoanId == 10)), Times.Once);
        }

        [Fact]
        public async Task DangNhap_DungThongTin_GhiNhatKyDangNhap()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoEmailAsync("nongdan@test.vn")).ReturnsAsync(TaoTaiKhoan("DungMatKhau1"));

            await _business.DangNhapAsync(
                new DangNhapRequest { Email = "nongdan@test.vn", MatKhau = "DungMatKhau1" });

            _nhatKyRepo.Verify(r => r.GhiAsync(It.Is<NhatKyHeThong>(
                n => n.HanhDong == "DANG_NHAP" && n.TaiKhoanId == 10)), Times.Once);
        }

        [Fact]
        public async Task LamMoiToken_TokenDaThuHoi_ThuHoiMoiPhienVaBaoLoi401()
        {
            _tokenRepo.Setup(r => r.LayTheoBamAsync("bam-token-cu")).ReturnsAsync(new TokenLamMoi
            {
                Id = 1,
                TaiKhoanId = 10,
                TokenBam = "bam-token-cu",
                HetHanLuc = DateTime.UtcNow.AddDays(3),
                ThuHoiLuc = DateTime.UtcNow.AddMinutes(-5)
            });

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.LamMoiTokenAsync("token-cu"));

            Assert.Equal(401, loi.MaTrangThai);
            _tokenRepo.Verify(r => r.ThuHoiTatCaAsync(10), Times.Once);
        }
    }
}