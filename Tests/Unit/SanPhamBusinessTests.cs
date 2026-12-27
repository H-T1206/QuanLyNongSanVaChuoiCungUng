using BLL;
using BLL.Interfaces;
using DAL;
using Model;
using Moq;

namespace Tests.Unit
{
    public class SanPhamBusinessTests
    {
        private const string KhoaCache = "san-pham:tat-ca";

        private readonly Mock<ISanPhamRepository> _repo = new();
        private readonly Mock<IBoNhoDem> _boNhoDem = new();
        private readonly Mock<INhatKyBusiness> _nhatKy = new();
        private readonly Mock<INguoiDungHienTai> _nguoiDung = new();
        private readonly SanPhamBusiness _business;

        public SanPhamBusinessTests()
        {
            _nguoiDung.Setup(n => n.Id).Returns(1);   // Admin Id 1 đang thao tác
            _business = new SanPhamBusiness(_repo.Object, _boNhoDem.Object, _nhatKy.Object, _nguoiDung.Object);
        }

        private static SanPham TaoSanPham(int id = 1, string ten = "Cà chua") => new()
        {
            Id = id,
            Ma = $"SP-{id:D4}",
            Ten = ten,
            NhomSanPham = "Quả",
            DonViTinh = "kg",
            SoNgayBaoQuan = 10
        };

        private static LuuSanPhamRequest TaoYeuCau(string ten = "Cà chua") => new()
        {
            Ten = ten,
            NhomSanPham = "Quả",
            DonViTinh = "kg",
            SoNgayBaoQuan = 10
        };

        // ---------- Thêm ----------

        [Fact]
        public async Task Them_TenDaTonTai_BaoLoi409VaKhongGhi()
        {
            _repo.Setup(r => r.TenDaTonTaiAsync("Cà chua", null)).ReturnsAsync(true);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.ThemAsync(TaoYeuCau(" Cà chua ")));

            Assert.Equal(409, loi.MaTrangThai);
            _repo.Verify(r => r.ThemAsync(It.IsAny<SanPham>()), Times.Never);
            _boNhoDem.Verify(b => b.XoaAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Them_HopLe_TraMaTuSinhGhiNhatKyVaXoaCache()
        {
            _repo.Setup(r => r.ThemAsync(It.IsAny<SanPham>())).ReturnsAsync(7);
            _repo.Setup(r => r.LayTheoIdAsync(7)).ReturnsAsync(TaoSanPham(7));

            var ketQua = await _business.ThemAsync(TaoYeuCau());

            Assert.Equal("SP-0007", ketQua.Ma);
            _repo.Verify(r => r.ThemAsync(It.Is<SanPham>(sp => sp.Ten == "Cà chua" && sp.NguoiTao == 1)), Times.Once);
            _nhatKy.Verify(n => n.GhiAsync("THEM_SAN_PHAM", "SanPham", "7",
                It.IsAny<object?>(), It.IsAny<object?>()), Times.Once);
            _boNhoDem.Verify(b => b.XoaAsync(KhoaCache), Times.Once);
        }

        // ---------- Cache ----------

        [Fact]
        public async Task LayTatCa_CoTrongCache_TraTuCacheKhongDocSql()
        {
            var tuCache = new List<SanPhamRutGon> { new() { Id = 1, Ma = "SP-0001", Ten = "Cà chua" } };
            _boNhoDem.Setup(b => b.LayAsync<List<SanPhamRutGon>>(KhoaCache)).ReturnsAsync(tuCache);

            var ketQua = await _business.LayTatCaAsync();

            Assert.Same(tuCache, ketQua);
            _repo.Verify(r => r.LayTatCaAsync(), Times.Never);   // không đụng SQL
        }

        [Fact]
        public async Task LayTatCa_ChuaCoCache_DocSqlRoiLuuVaoCache()
        {
            _boNhoDem.Setup(b => b.LayAsync<List<SanPhamRutGon>>(KhoaCache)).ReturnsAsync((List<SanPhamRutGon>?)null);
            _repo.Setup(r => r.LayTatCaAsync()).ReturnsAsync([TaoSanPham(1), TaoSanPham(2, "Dưa lưới")]);

            var ketQua = await _business.LayTatCaAsync();

            Assert.Equal(2, ketQua.Count);
            _repo.Verify(r => r.LayTatCaAsync(), Times.Once);
            _boNhoDem.Verify(b => b.LuuAsync(KhoaCache,
                It.Is<List<SanPhamRutGon>>(ds => ds.Count == 2), TimeSpan.FromMinutes(30)), Times.Once);
        }

        // ---------- Sửa ----------

        [Fact]
        public async Task CapNhat_TrungTenSanPhamKhac_BaoLoi409()
        {
            _repo.Setup(r => r.LayTheoIdAsync(1)).ReturnsAsync(TaoSanPham(1));
            _repo.Setup(r => r.TenDaTonTaiAsync("Dưa lưới", 1)).ReturnsAsync(true);   // bỏ qua chính nó (Id 1)

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.CapNhatAsync(1, TaoYeuCau("Dưa lưới")));

            Assert.Equal(409, loi.MaTrangThai);
            _repo.Verify(r => r.CapNhatAsync(It.IsAny<SanPham>()), Times.Never);
        }

        // ---------- Xoá ----------

        [Fact]
        public async Task Xoa_KhongTonTai_BaoLoi404()
        {
            _repo.Setup(r => r.LayTheoIdAsync(99)).ReturnsAsync((SanPham?)null);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.XoaAsync(99));

            Assert.Equal(404, loi.MaTrangThai);
            _repo.Verify(r => r.XoaMemAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task Xoa_TonTai_XoaMemGhiNhatKyVaXoaCache()
        {
            _repo.Setup(r => r.LayTheoIdAsync(6)).ReturnsAsync(TaoSanPham(6, "Bắp cải"));

            await _business.XoaAsync(6);

            _repo.Verify(r => r.XoaMemAsync(6, 1), Times.Once);   // xoá mềm, người xoá là Admin Id 1
            _nhatKy.Verify(n => n.GhiAsync("XOA_SAN_PHAM", "SanPham", "6",
                It.IsAny<object?>(), It.IsAny<object?>()), Times.Once);
            _boNhoDem.Verify(b => b.XoaAsync(KhoaCache), Times.Once);
        }
    }
}