using BLL.Interfaces;
using DAL;
using Model;

namespace BLL
{
    public class LoNongSanBusiness(
        ILoNongSanRepository loRepo,
        ITrangTraiRepository trangTraiRepo,
        ISanPhamRepository sanPhamRepo,
        INhatKyBusiness nhatKy,
        INguoiDungHienTai nguoiDung) : ILoNongSanBusiness
    {
        private const string TenBang = "LoNongSan";

        // ---------- Xem, tìm kiếm ----------

        public async Task<KetQuaPhanTrang<LoNongSanChiTiet>> TimKiemAsync(TimKiemLoNongSanRequest dk)
        {
            // Nông dân chỉ thấy lô của mình; Admin, đại lý, siêu thị xem được mọi lô
            int? nongDanId = LaNongDan ? IdNguoiDung() : null;

            var (danhSach, tong) = await loRepo.TimKiemAsync(dk, nongDanId);
            return new KetQuaPhanTrang<LoNongSanChiTiet>
            {
                DuLieu = danhSach.Select(ChuyenChiTiet).ToList(),
                Trang = dk.Trang,
                SoDong = dk.SoDong,
                TongSoBanGhi = tong
            };
        }

        public async Task<LoNongSanChiTiet> LayTheoIdAsync(int id)
            => ChuyenChiTiet(await LayLoDuocXemAsync(id));

        public async Task<IEnumerable<SuKienTruyXuat>> LayHanhTrinhAsync(int id)
        {
            await LayLoDuocXemAsync(id);   // không được xem lô thì cũng không được xem hành trình
            return await loRepo.LayHanhTrinhAsync(id);
        }

        // ---------- Đăng ký ----------

        public async Task<LoNongSanChiTiet> DangKyAsync(LuuLoNongSanRequest yc)
        {
            var (lo, diaDiem) = await TaoTuYeuCauAsync(yc);
            lo.TrangThai = TrangThaiLo.DaDangKy;
            lo.NguoiTao = IdNguoiDung();

            var idMoi = await loRepo.ThemAsync(lo, diaDiem);

            await nhatKy.GhiAsync("DANG_KY_LO", TenBang, idMoi.ToString(), null, AnhChup(lo));
            return ChuyenChiTiet((await loRepo.LayTheoIdAsync(idMoi))!);   // đọc lại để có mã lô
        }

        // ---------- Sửa ----------

        public async Task CapNhatAsync(int id, LuuLoNongSanRequest yc)
        {
            var cu = await LayLoDuocXemAsync(id);
            KiemTraConSuaDuoc(cu.TrangThai == TrangThaiLo.DaDangKy);

            var (moi, diaDiem) = await TaoTuYeuCauAsync(yc);
            moi.Id = id;
            moi.NguoiCapNhat = IdNguoiDung();

            // Kiểm tra lại lần nữa ngay trong câu UPDATE, phòng khi Admin vừa kiểm định xong
            KiemTraConSuaDuoc(await loRepo.CapNhatAsync(moi, diaDiem));

            await nhatKy.GhiAsync("SUA_LO", TenBang, id.ToString(), AnhChup(cu), AnhChup(moi));
        }

        // ---------- Hàm phụ ----------

        private bool LaNongDan => nguoiDung.VaiTro == VaiTroHeThong.NongDan;

        private int IdNguoiDung() => nguoiDung.Id
            ?? throw new NghiepVuException(401, "Chưa đăng nhập");

        private static void KiemTraConSuaDuoc(bool duoc)
        {
            if (!duoc)
                throw new NghiepVuException(409, "Lô đã kiểm định nên không sửa được nữa");
        }

        private async Task<LoNongSan> LayLoDuocXemAsync(int id)
        {
            var lo = await loRepo.LayTheoIdAsync(id)
                ?? throw new NghiepVuException(404, "Không tìm thấy lô nông sản");
            if (LaNongDan && lo.ChuTrangTraiId != IdNguoiDung())
                throw new NghiepVuException(403, "Bạn chỉ được thao tác trên lô của mình");
            return lo;
        }

        // Kiểm tra dữ liệu nhập và tính hạn sử dụng, dùng chung cho đăng ký và sửa
        private async Task<(LoNongSan Lo, string DiaDiem)> TaoTuYeuCauAsync(LuuLoNongSanRequest yc)
        {
            var trangTrai = await trangTraiRepo.LayTheoIdAsync(yc.TrangTraiId!.Value)
                ?? throw new NghiepVuException(400, "Không tìm thấy trang trại");
            if (trangTrai.ChuTrangTraiId != IdNguoiDung())
                throw new NghiepVuException(403, "Bạn chỉ được đăng ký lô cho trang trại của mình");

            var sanPham = await sanPhamRepo.LayTheoIdAsync(yc.SanPhamId!.Value)
                ?? throw new NghiepVuException(400, "Không tìm thấy sản phẩm");

            var homNay = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));   // ngày theo giờ Việt Nam
            var ngayThuHoach = yc.NgayThuHoach!.Value;
            if (ngayThuHoach > homNay)
                throw new NghiepVuException(400, "Ngày thu hoạch không được ở tương lai");

            // Hạn sử dụng = ngày thu hoạch + số ngày bảo quản của sản phẩm
            var hanSuDung = ngayThuHoach.AddDays(sanPham.SoNgayBaoQuan);
            if (hanSuDung < homNay)
                throw new NghiepVuException(400, $"Lô đã hết hạn từ ngày {hanSuDung:dd/MM/yyyy}, không đăng ký được");

            var lo = new LoNongSan
            {
                TrangTraiId = trangTrai.Id,
                SanPhamId = sanPham.Id,
                NgayThuHoach = ngayThuHoach.ToDateTime(TimeOnly.MinValue),
                HanSuDung = hanSuDung.ToDateTime(TimeOnly.MinValue),
                SoLuong = yc.SoLuong!.Value,
                GhiChu = string.IsNullOrWhiteSpace(yc.GhiChu) ? null : yc.GhiChu.Trim()
            };

            // Địa điểm của sự kiện: tên trang trại, địa chỉ, tỉnh
            var diaDiem = string.Join(", ", new[] { trangTrai.Ten, trangTrai.DiaChi, trangTrai.Tinh }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
            if (diaDiem.Length > 300) diaDiem = diaDiem[..300];   // cột DiaDiem chỉ chứa 300 ký tự

            return (lo, diaDiem);
        }

        // Những trường đưa vào nhật ký
        private static object AnhChup(LoNongSan lo) => new
        {
            lo.TrangTraiId,
            lo.SanPhamId,
            NgayThuHoach = lo.NgayThuHoach.ToString("dd/MM/yyyy"),
            HanSuDung = lo.HanSuDung.ToString("dd/MM/yyyy"),
            lo.SoLuong,
            lo.GhiChu
        };

        private static LoNongSanChiTiet ChuyenChiTiet(LoNongSan lo) => new()
        {
            Id = lo.Id,
            Ma = lo.Ma,
            TrangTraiId = lo.TrangTraiId,
            TenTrangTrai = lo.TenTrangTrai,
            TenChuTrangTrai = lo.TenChuTrangTrai,
            SanPhamId = lo.SanPhamId,
            TenSanPham = lo.TenSanPham,
            DonViTinh = lo.DonViTinh,
            NgayThuHoach = DateOnly.FromDateTime(lo.NgayThuHoach),
            SoLuong = lo.SoLuong,
            HanSuDung = DateOnly.FromDateTime(lo.HanSuDung),
            TrangThai = lo.TrangThai,
            GhiChu = lo.GhiChu,
            NgayTao = lo.NgayTao
        };
    }
}