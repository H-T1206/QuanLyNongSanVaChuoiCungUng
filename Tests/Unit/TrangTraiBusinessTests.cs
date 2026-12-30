using BLL;
using BLL.Interfaces;
using DAL;
using Model;
using Moq;

namespace Tests.Unit
{
    public class TrangTraiBusinessTests
    {
        private const int IdAdmin = 1;
        private const int IdNongDan1 = 2;
        private const int IdNongDan2 = 5;

        private readonly Mock<ITrangTraiRepository> _repo = new();
        private readonly Mock<ITaiKhoanRepository> _taiKhoanRepo = new();
        private readonly Mock<INhatKyBusiness> _nhatKy = new();
        private readonly Mock<INguoiDungHienTai> _nguoiDung = new();
        private readonly TrangTraiBusiness _business;

        public TrangTraiBusinessTests()
        {
            _business = new TrangTraiBusiness(_repo.Object, _taiKhoanRepo.Object, _nhatKy.Object, _nguoiDung.Object);
        }

        // Giả làm người đang đăng nhập
        private void DangNhapLa(int id, string vaiTro)
        {
            _nguoiDung.Setup(n => n.Id).Returns(id);
            _nguoiDung.Setup(n => n.VaiTro).Returns(vaiTro);
        }

        private static TrangTrai TaoTrangTrai(int id, int chuId) => new()
        {
            Id = id,
            Ma = $"TT-{id:D4}",
            Ten = "Vườn rau",
            ChuTrangTraiId = chuId
        };

        private static LuuTrangTraiRequest TaoYeuCau(int? chuId = null) => new()
        {
            Ten = "Vườn rau",
            ChuTrangTraiId = chuId,
            DiaChi = "Xã Củ Chi",
            Tinh = "TP Hồ Chí Minh",
            DienTichHa = 1.5m
        };

        // ---------- Xem ----------

        [Fact]
        public async Task TimKiem_NongDan_ChiLayTrangTraiCuaMinh()
        {
            DangNhapLa(IdNongDan1, VaiTroHeThong.NongDan);
            _repo.Setup(r => r.TimKiemAsync(It.IsAny<TimKiemTrangTraiRequest>()))
                 .ReturnsAsync(((IEnumerable<TrangTrai>)[], 0));

            // Cố tình xin xem trang trại của nông dân 2
            await _business.TimKiemAsync(new TimKiemTrangTraiRequest { ChuTrangTraiId = IdNongDan2 });

            _repo.Verify(r => r.TimKiemAsync(
                It.Is<TimKiemTrangTraiRequest>(dk => dk.ChuTrangTraiId == IdNongDan1)), Times.Once);
        }

        // ---------- Thêm ----------

        [Fact]
        public async Task Them_NongDanGuiChuLaNguoiKhac_ChuVanLaChinhMinh()
        {
            DangNhapLa(IdNongDan1, VaiTroHeThong.NongDan);
            _repo.Setup(r => r.ThemAsync(It.IsAny<TrangTrai>())).ReturnsAsync(9);
            _repo.Setup(r => r.LayTheoIdAsync(9)).ReturnsAsync(TaoTrangTrai(9, IdNongDan1));

            await _business.ThemAsync(TaoYeuCau(chuId: IdNongDan2));

            _repo.Verify(r => r.ThemAsync(It.Is<TrangTrai>(tt => tt.ChuTrangTraiId == IdNongDan1)), Times.Once);
        }

        [Fact]
        public async Task Them_AdminKhongChonChu_BaoLoi400()
        {
            DangNhapLa(IdAdmin, VaiTroHeThong.Admin);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.ThemAsync(TaoYeuCau()));

            Assert.Equal(400, loi.MaTrangThai);
        }

        [Fact]
        public async Task Them_ChuKhongPhaiNongDan_BaoLoi400()
        {
            DangNhapLa(IdAdmin, VaiTroHeThong.Admin);
            _taiKhoanRepo.Setup(r => r.LayTheoIdAsync(3))
                         .ReturnsAsync(new TaiKhoan { Id = 3, MaVaiTro = VaiTroHeThong.DaiLy });

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.ThemAsync(TaoYeuCau(chuId: 3)));

            Assert.Equal(400, loi.MaTrangThai);
            _repo.Verify(r => r.ThemAsync(It.IsAny<TrangTrai>()), Times.Never);
        }

        [Fact]
        public async Task Them_TrungTen_BaoLoi409()
        {
            DangNhapLa(IdNongDan1, VaiTroHeThong.NongDan);
            _repo.Setup(r => r.TenDaTonTaiAsync("Vườn rau", IdNongDan1, null)).ReturnsAsync(true);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.ThemAsync(TaoYeuCau()));

            Assert.Equal(409, loi.MaTrangThai);
        }

        // ---------- Sửa ----------

        [Fact]
        public async Task CapNhat_NongDanSuaCuaNguoiKhac_BaoLoi403VaKhongLuu()
        {
            DangNhapLa(IdNongDan1, VaiTroHeThong.NongDan);
            _repo.Setup(r => r.LayTheoIdAsync(2)).ReturnsAsync(TaoTrangTrai(2, IdNongDan2));

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.CapNhatAsync(2, TaoYeuCau()));

            Assert.Equal(403, loi.MaTrangThai);
            _repo.Verify(r => r.CapNhatAsync(It.IsAny<TrangTrai>()), Times.Never);
        }

        // ---------- Xoá ----------

        [Fact]
        public async Task Xoa_DaCoLoNongSan_BaoLoi409VaKhongXoa()
        {
            DangNhapLa(IdNongDan1, VaiTroHeThong.NongDan);
            _repo.Setup(r => r.LayTheoIdAsync(1)).ReturnsAsync(TaoTrangTrai(1, IdNongDan1));
            _repo.Setup(r => r.CoLoNongSanAsync(1)).ReturnsAsync(true);

            var loi = await Assert.ThrowsAsync<NghiepVuException>(() => _business.XoaAsync(1));

            Assert.Equal(409, loi.MaTrangThai);
            _repo.Verify(r => r.XoaMemAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task Xoa_HopLe_XoaMemVaGhiNhatKy()
        {
            DangNhapLa(IdNongDan1, VaiTroHeThong.NongDan);
            _repo.Setup(r => r.LayTheoIdAsync(1)).ReturnsAsync(TaoTrangTrai(1, IdNongDan1));

            await _business.XoaAsync(1);

            _repo.Verify(r => r.XoaMemAsync(1, IdNongDan1), Times.Once);
            _nhatKy.Verify(n => n.GhiAsync("XOA_TRANG_TRAI", "TrangTrai", "1",
                It.IsAny<object?>(), It.IsAny<object?>()), Times.Once);
        }
    }
}