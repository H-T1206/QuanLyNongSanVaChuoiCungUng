using BLL;
using BLL.Interfaces;
using DAL;
using Model;
using Moq;

namespace Tests.Unit
{
    public class DoiTacBusinessTests
    {
        private const int IdDaiLy1 = 3;      // tài khoản daily1
        private const int IdSieuThi1 = 4;    // tài khoản sieuthi1

        private readonly Mock<IDoiTacRepository> _repo = new();
        private readonly Mock<ITaiKhoanRepository> _taiKhoanRepo = new();
        private readonly Mock<INhatKyBusiness> _nhatKy = new();
        private readonly Mock<INguoiDungHienTai> _nguoiDung = new();
        private readonly DoiTacBusiness _business;

        public DoiTacBusinessTests()
        {
            _nguoiDung.Setup(n => n.Id).Returns(1);   // Admin Id 1 đang thao tác

            // Hai tài khoản có sẵn
            _taiKhoanRepo.Setup(r => r.LayTheoIdAsync(IdDaiLy1))
                         .ReturnsAsync(new TaiKhoan { Id = IdDaiLy1, MaVaiTro = VaiTroHeThong.DaiLy });
            _taiKhoanRepo.Setup(r => r.LayTheoIdAsync(IdSieuThi1))
                         .ReturnsAsync(new TaiKhoan { Id = IdSieuThi1, MaVaiTro = VaiTroHeThong.SieuThi });

            _business = new DoiTacBusiness(_repo.Object, _taiKhoanRepo.Object, _nhatKy.Object, _nguoiDung.Object);
        }

        private static DoiTac TaoDoiTac(int id, int? taiKhoanId = null) => new()
        {
            Id = id,
            Ma = $"DL-{id:D4}",
            Ten = "Đại lý Hưng Yên",
            TaiKhoanQuanLyId = taiKhoanId
        };

        private static LuuDoiTacRequest TaoYeuCau(int? taiKhoanId = null) => new()
        {
            Ten = "Đại lý Hưng Yên",
            TaiKhoanQuanLyId = taiKhoanId,
            DiaChi = "25 Điện Biên, Hưng Yên",
            SoDienThoai = "0912345678"
        };

        // ---------- Thêm ----------

        [Fact]
        public async Task Them_DaiLy_LuuVaoBangDaiLyVaGhiNhatKy()
        {
            _repo.Setup(r => r.ThemAsync(LoaiDoiTac.DaiLy, It.IsAny<DoiTac>())).ReturnsAsync(9);
            _repo.Setup(r => r.LayTheoIdAsync(LoaiDoiTac.DaiLy, 9)).ReturnsAsync(TaoDoiTac(9, IdDaiLy1));

            var ketQua = await _business.ThemAsync(LoaiDoiTac.DaiLy, TaoYeuCau(IdDaiLy1));

            Assert.Equal("DL-0009", ketQua.Ma);
            _nhatKy.Verify(n => n.GhiAsync("THEM_DAI_LY", "DaiLy", "9",
                It.IsAny<object?>(), It.IsAny<object?>()), Times.Once);
        }

        [Fact]
        public async Task Them_TrungTen_BaoLoi409()
        {
            _repo.Setup(r => r.TenDaTonTaiAsync(LoaiDoiTac.DaiLy, "Đại lý Hưng Yên", null)).ReturnsAsync(true);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => _business.ThemAsync(LoaiDoiTac.DaiLy, TaoYeuCau()));

            Assert.Equal(409, loi.MaTrangThai);
        }

        [Fact]
        public async Task Them_DaiLyGanTaiKhoanSieuThi_BaoLoi400VaKhongLuu()
        {
            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => _business.ThemAsync(LoaiDoiTac.DaiLy, TaoYeuCau(IdSieuThi1)));

            Assert.Equal(400, loi.MaTrangThai);
            _repo.Verify(r => r.ThemAsync(It.IsAny<LoaiDoiTac>(), It.IsAny<DoiTac>()), Times.Never);
        }

        [Fact]
        public async Task Them_TaiKhoanDaQuanLyDaiLyKhac_BaoLoi409()
        {
            _repo.Setup(r => r.TaiKhoanDaDuocGanAsync(LoaiDoiTac.DaiLy, IdDaiLy1, null)).ReturnsAsync(true);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => _business.ThemAsync(LoaiDoiTac.DaiLy, TaoYeuCau(IdDaiLy1)));

            Assert.Equal(409, loi.MaTrangThai);
        }

        // ---------- Sửa ----------

        [Fact]
        public async Task CapNhat_GiuNguyenTaiKhoan_LuuDuoc()
        {
            _repo.Setup(r => r.LayTheoIdAsync(LoaiDoiTac.DaiLy, 1)).ReturnsAsync(TaoDoiTac(1, IdDaiLy1));

            await _business.CapNhatAsync(LoaiDoiTac.DaiLy, 1, TaoYeuCau(IdDaiLy1));

            _repo.Verify(r => r.CapNhatAsync(LoaiDoiTac.DaiLy,
                It.Is<DoiTac>(dt => dt.Id == 1 && dt.TaiKhoanQuanLyId == IdDaiLy1)), Times.Once);
        }

        // ---------- Xoá ----------

        [Fact]
        public async Task Xoa_DaiLyDangCoKho_BaoLoi409VaKhongXoa()
        {
            _repo.Setup(r => r.LayTheoIdAsync(LoaiDoiTac.DaiLy, 1)).ReturnsAsync(TaoDoiTac(1));
            _repo.Setup(r => r.DangDuocDungAsync(LoaiDoiTac.DaiLy, 1)).ReturnsAsync(true);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => _business.XoaAsync(LoaiDoiTac.DaiLy, 1));

            Assert.Equal(409, loi.MaTrangThai);
            _repo.Verify(r => r.XoaMemAsync(It.IsAny<LoaiDoiTac>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task Xoa_SieuThiKhongTonTai_BaoLoi404()
        {
            var loi = await Assert.ThrowsAsync<NghiepVuException>(
                () => _business.XoaAsync(LoaiDoiTac.SieuThi, 99));

            Assert.Equal(404, loi.MaTrangThai);
        }
    }
}