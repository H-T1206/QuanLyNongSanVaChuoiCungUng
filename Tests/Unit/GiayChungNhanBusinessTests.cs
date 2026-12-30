using System.Text;
using BLL;
using BLL.Interfaces;
using DAL;
using Model;
using Moq;

namespace Tests.Unit
{
    public class GiayChungNhanBusinessTests
    {
        private readonly Mock<IGiayChungNhanRepository> _repo = new();
        private readonly Mock<ILoNongSanBusiness> _loBusiness = new();
        private readonly Mock<ILuuTruTep> _luuTruTep = new();
        private readonly Mock<INhatKyBusiness> _nhatKy = new();
        private readonly Mock<INguoiDungHienTai> _nguoiDung = new();
        private readonly GiayChungNhanBusiness _business;

        public GiayChungNhanBusinessTests()
        {
            _nguoiDung.Setup(n => n.Id).Returns(2);
            LoDangO(TrangThaiLo.DaDangKy);

            _business = new GiayChungNhanBusiness(_repo.Object, _loBusiness.Object, _luuTruTep.Object,
                                                  _nhatKy.Object, _nguoiDung.Object);
        }

        private void LoDangO(string trangThai)
            => _loBusiness.Setup(b => b.LayTheoIdAsync(1))
                          .ReturnsAsync(new LoNongSanChiTiet { Id = 1, TrangThai = trangThai });

        private static MemoryStream TaoTep(string noiDung) => new(Encoding.ASCII.GetBytes(noiDung));

        private Task<GiayChungNhanChiTiet> TaiLen(string noiDung, string tenTep)
            => _business.ThemAsync(1, new ThemGiayChungNhanRequest { Loai = "VietGAP" }, TaoTep(noiDung), tenTep);

        [Fact]
        public async Task TaiLen_PdfHopLe_LuuTepVaLuuTenTep()
        {
            _luuTruTep.Setup(l => l.LuuAsync(It.IsAny<Stream>(), ".pdf")).ReturnsAsync("abc.pdf");
            _repo.Setup(r => r.ThemAsync(It.IsAny<GiayChungNhan>())).ReturnsAsync(9);
            _repo.Setup(r => r.LayTheoIdAsync(1, 9))
                 .ReturnsAsync(new GiayChungNhan { Id = 9, Loai = "VietGAP", DuongDanFile = "abc.pdf" });

            var ketQua = await TaiLen("%PDF-1.4 noi dung", "chungnhan.PDF");

            Assert.Equal("pdf", ketQua.DinhDang);
            _repo.Verify(r => r.ThemAsync(It.Is<GiayChungNhan>(g => g.DuongDanFile == "abc.pdf")), Times.Once);
        }

        [Theory]
        [InlineData("noi dung", "ghichu.txt")]       // sai đuôi
        [InlineData("MZ chuong trinh", "gia.pdf")]   // đuôi đúng nhưng nội dung không phải PDF
        public async Task TaiLen_TepSai_BaoLoi400VaKhongLuu(string noiDung, string tenTep)
        {
            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => TaiLen(noiDung, tenTep));

            Assert.Equal(400, loi.MaTrangThai);
            _luuTruTep.Verify(l => l.LuuAsync(It.IsAny<Stream>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task TaiLen_Qua5MB_BaoLoi400()
        {
            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => TaiLen("%PDF" + new string('a', 5 * 1024 * 1024), "to.pdf"));

            Assert.Equal(400, loi.MaTrangThai);
        }

        [Fact]
        public async Task TaiLen_LoDaKiemDinh_BaoLoi409()
        {
            LoDangO(TrangThaiLo.DaKiemDinh);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => TaiLen("%PDF-1.4", "chungnhan.pdf"));

            Assert.Equal(409, loi.MaTrangThai);
        }
    }
}