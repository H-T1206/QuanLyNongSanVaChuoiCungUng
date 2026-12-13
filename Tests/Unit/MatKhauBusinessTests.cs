using BLL;
using BLL.Interfaces;
using DAL;
using Model;
using Moq;

namespace Tests.Unit
{
    public class MatKhauBusinessTests
    {
        private readonly Mock<ITaiKhoanRepository> _taiKhoanRepo = new();
        private readonly Mock<ITokenLamMoiRepository> _tokenRepo = new();
        private readonly Mock<IMaDatLaiMatKhauRepository> _maRepo = new();
        private readonly Mock<ITokenService> _tokenService = new();
        private readonly Mock<IEmailService> _email = new();
        private readonly MatKhauBusiness _business;

        public MatKhauBusinessTests()
        {
            // Giả lập băm: "abc" → "bam-abc" để dễ kiểm tra
            _tokenService.Setup(t => t.BamToken(It.IsAny<string>())).Returns<string>(s => "bam-" + s);
            _business = new MatKhauBusiness(_taiKhoanRepo.Object, _tokenRepo.Object, _maRepo.Object,
                _tokenService.Object, _email.Object,
                new CauHinhDatLaiMatKhau { ThoiHanPhut = 30, DuongDanWeb = "https://web/dat-lai" });
        }

        private static TaiKhoan TaoTaiKhoan(bool biKhoa = false) => new()
        {
            Id = 10,
            Email = "nongdan@test.vn",
            HoTen = "Nông dân A",
            VaiTroId = 2,
            MaVaiTro = "NONG_DAN",
            BiKhoa = biKhoa
        };

        [Fact]
        public async Task QuenMatKhau_EmailKhongTonTai_KhongLuuMaVaKhongGuiEmail()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoEmailAsync("khongcoai@test.vn")).ReturnsAsync((TaiKhoan?)null);

            await _business.QuenMatKhauAsync(new QuenMatKhauRequest { Email = "khongcoai@test.vn" });

            // Không ném lỗi (API vẫn trả 200), nhưng không làm gì cả
            _maRepo.Verify(r => r.LuuAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<TimeSpan>()), Times.Never);
            _email.Verify(e => e.GuiAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task QuenMatKhau_EmailHopLe_LuuBanBamVaGuiMaGocQuaEmail()
        {
            _taiKhoanRepo.Setup(r => r.LayTheoEmailAsync("nongdan@test.vn")).ReturnsAsync(TaoTaiKhoan());
            string? maBamDaLuu = null;
            string? noiDungEmail = null;
            _maRepo.Setup(r => r.LuuAsync(It.IsAny<string>(), 10, TimeSpan.FromMinutes(30)))
                   .Callback<string, int, TimeSpan>((maBam, _, _) => maBamDaLuu = maBam)
                   .Returns(Task.CompletedTask);
            _email.Setup(e => e.GuiAsync("nongdan@test.vn", It.IsAny<string>(), It.IsAny<string>()))
                  .Callback<string, string, string>((_, _, noiDung) => noiDungEmail = noiDung)
                  .Returns(Task.CompletedTask);

            await _business.QuenMatKhauAsync(new QuenMatKhauRequest { Email = " NongDan@test.vn " });

            Assert.NotNull(maBamDaLuu);
            var maGoc = maBamDaLuu!.Substring("bam-".Length);
            Assert.Equal(64, maGoc.Length);                    // 32 byte → 64 ký tự hex
            Assert.Contains(maGoc, noiDungEmail);              // email chứa mã GỐC
            Assert.DoesNotContain(maBamDaLuu, noiDungEmail);   // email không chứa bản băm
        }

        [Fact]
        public async Task DatLaiMatKhau_MaKhongHopLe_BaoLoi400VaKhongDoiMatKhau()
        {
            _maRepo.Setup(r => r.LayVaXoaAsync("bam-ma-sai")).ReturnsAsync((int?)null);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.DatLaiMatKhauAsync(
                new DatLaiMatKhauRequest { Token = "ma-sai", MatKhauMoi = "MatKhauMoi123" }));

            Assert.Equal(400, loi.MaTrangThai);
            _taiKhoanRepo.Verify(r => r.CapNhatMatKhauAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task DatLaiMatKhau_MaHopLe_DoiMatKhauDaBamVaThuHoiMoiPhien()
        {
            _maRepo.Setup(r => r.LayVaXoaAsync("bam-ma-dung")).ReturnsAsync(10);
            _taiKhoanRepo.Setup(r => r.LayTheoIdAsync(10)).ReturnsAsync(TaoTaiKhoan());
            string? matKhauBamDaLuu = null;
            _taiKhoanRepo.Setup(r => r.CapNhatMatKhauAsync(10, It.IsAny<string>()))
                         .Callback<int, string>((_, bam) => matKhauBamDaLuu = bam)
                         .Returns(Task.CompletedTask);

            await _business.DatLaiMatKhauAsync(
                new DatLaiMatKhauRequest { Token = "ma-dung", MatKhauMoi = "MatKhauMoi123" });

            Assert.NotNull(matKhauBamDaLuu);
            Assert.NotEqual("MatKhauMoi123", matKhauBamDaLuu);                         // không lưu mật khẩu gốc
            Assert.True(BCrypt.Net.BCrypt.Verify("MatKhauMoi123", matKhauBamDaLuu));   // đúng là bản băm của mật khẩu mới
            _tokenRepo.Verify(r => r.ThuHoiTatCaAsync(10), Times.Once);
        }
    }
}