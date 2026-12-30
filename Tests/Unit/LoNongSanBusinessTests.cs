using BLL;
using BLL.Interfaces;
using DAL;
using Model;
using Moq;

namespace Tests.Unit
{
    public class LoNongSanBusinessTests
    {
        private const int IdNongDan1 = 2;
        private const int IdNongDan2 = 5;

        private readonly Mock<ILoNongSanRepository> _loRepo = new();
        private readonly Mock<ITrangTraiRepository> _trangTraiRepo = new();
        private readonly Mock<ISanPhamRepository> _sanPhamRepo = new();
        private readonly Mock<INhatKyBusiness> _nhatKy = new();
        private readonly Mock<INguoiDungHienTai> _nguoiDung = new();
        private readonly LoNongSanBusiness _business;

        private static readonly DateOnly HomNay = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));

        public LoNongSanBusinessTests()
        {
            DangNhapLa(IdNongDan1, VaiTroHeThong.NongDan);

            // Trang trại 1 của nông dân 1, trang trại 2 của nông dân 2, cà chua bảo quản 10 ngày
            _trangTraiRepo.Setup(r => r.LayTheoIdAsync(1))
                          .ReturnsAsync(new TrangTrai { Id = 1, Ten = "Đà Lạt", ChuTrangTraiId = IdNongDan1 });
            _trangTraiRepo.Setup(r => r.LayTheoIdAsync(2))
                          .ReturnsAsync(new TrangTrai { Id = 2, Ten = "Mộc Châu", ChuTrangTraiId = IdNongDan2 });
            _sanPhamRepo.Setup(r => r.LayTheoIdAsync(1))
                        .ReturnsAsync(new SanPham { Id = 1, Ten = "Cà chua", SoNgayBaoQuan = 10 });

            _business = new LoNongSanBusiness(_loRepo.Object, _trangTraiRepo.Object, _sanPhamRepo.Object,
                                              _nhatKy.Object, _nguoiDung.Object);
        }

        private void DangNhapLa(int id, string vaiTro)
        {
            _nguoiDung.Setup(n => n.Id).Returns(id);
            _nguoiDung.Setup(n => n.VaiTro).Returns(vaiTro);
        }

        private static LuuLoNongSanRequest TaoYeuCau(DateOnly ngayThuHoach, int trangTraiId = 1) => new()
        {
            TrangTraiId = trangTraiId,
            SanPhamId = 1,
            NgayThuHoach = ngayThuHoach,
            SoLuong = 500
        };

        private static LoNongSan TaoLo(string trangThai) => new()
        {
            Id = 1,
            Ma = "LOT-2026-00001",
            ChuTrangTraiId = IdNongDan1,
            TrangThai = trangThai
        };

        // ---------- Đăng ký ----------

        [Fact]
        public async Task DangKy_HopLe_TuTinhHanSuDungVaTrangThai()
        {
            var hanDung = HomNay.AddDays(10).ToDateTime(TimeOnly.MinValue);   // thu hoạch hôm nay + 10 ngày
            _loRepo.Setup(r => r.ThemAsync(It.IsAny<LoNongSan>(), It.IsAny<string>())).ReturnsAsync(1);
            _loRepo.Setup(r => r.LayTheoIdAsync(1)).ReturnsAsync(TaoLo(TrangThaiLo.DaDangKy));

            await _business.DangKyAsync(TaoYeuCau(HomNay));

            _loRepo.Verify(r => r.ThemAsync(
                It.Is<LoNongSan>(lo => lo.HanSuDung == hanDung && lo.TrangThai == TrangThaiLo.DaDangKy),
                It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task DangKy_TrangTraiNguoiKhac_BaoLoi403()
        {
            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => _business.DangKyAsync(TaoYeuCau(HomNay, trangTraiId: 2)));

            Assert.Equal(403, loi.MaTrangThai);
        }

        // 1: ngày mai (tương lai); -11: thu hoạch 11 ngày trước, chỉ bảo quản được 10 ngày
        [Theory]
        [InlineData(1)]
        [InlineData(-11)]
        public async Task DangKy_NgayThuHoachSai_BaoLoi400VaKhongLuu(int soNgay)
        {
            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => _business.DangKyAsync(TaoYeuCau(HomNay.AddDays(soNgay))));

            Assert.Equal(400, loi.MaTrangThai);
            _loRepo.Verify(r => r.ThemAsync(It.IsAny<LoNongSan>(), It.IsAny<string>()), Times.Never);
        }

        // ---------- Sửa ----------

        [Fact]
        public async Task CapNhat_LoDaKiemDinh_BaoLoi409VaKhongLuu()
        {
            _loRepo.Setup(r => r.LayTheoIdAsync(1)).ReturnsAsync(TaoLo(TrangThaiLo.DaKiemDinh));

            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => _business.CapNhatAsync(1, TaoYeuCau(HomNay)));

            Assert.Equal(409, loi.MaTrangThai);
            _loRepo.Verify(r => r.CapNhatAsync(It.IsAny<LoNongSan>(), It.IsAny<string>()), Times.Never);
        }

        // ---------- Xem ----------

        [Fact]
        public async Task XemLo_CuaNongDanKhac_BaoLoi403()
        {
            DangNhapLa(IdNongDan2, VaiTroHeThong.NongDan);
            _loRepo.Setup(r => r.LayTheoIdAsync(1)).ReturnsAsync(TaoLo(TrangThaiLo.DaDangKy));

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.LayTheoIdAsync(1));

            Assert.Equal(403, loi.MaTrangThai);
        }

        [Fact]
        public async Task XemLo_DaiLy_XemDuocLoCuaMoiNongDan()
        {
            DangNhapLa(3, VaiTroHeThong.DaiLy);
            _loRepo.Setup(r => r.LayTheoIdAsync(1)).ReturnsAsync(TaoLo(TrangThaiLo.DaDangKy));

            var lo = await _business.LayTheoIdAsync(1);

            Assert.Equal("LOT-2026-00001", lo.Ma);
        }
    }
}