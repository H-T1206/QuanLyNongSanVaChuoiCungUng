using BLL.Interfaces;
using DAL;
using Model;

namespace BLL
{
    public class TrangTraiBusiness(
        ITrangTraiRepository trangTraiRepo,
        ITaiKhoanRepository taiKhoanRepo,
        INhatKyBusiness nhatKy,
        INguoiDungHienTai nguoiDung) : ITrangTraiBusiness
    {
        private const string TenBang = "TrangTrai";

        // ---------- Xem ----------

        public async Task<KetQuaPhanTrang<TrangTraiChiTiet>> TimKiemAsync(TimKiemTrangTraiRequest dk)
        {
            var (id, laAdmin) = NguoiGoi();

            // Nông dân: luôn chỉ thấy trang trại của mình, dù gửi ChuTrangTraiId nào lên
            if (!laAdmin) dk.ChuTrangTraiId = id;

            var (danhSach, tong) = await trangTraiRepo.TimKiemAsync(dk);
            return new KetQuaPhanTrang<TrangTraiChiTiet>
            {
                DuLieu = danhSach.Select(ChuyenChiTiet).ToList(),
                Trang = dk.Trang,
                SoDong = dk.SoDong,
                TongSoBanGhi = tong
            };
        }

        public async Task<TrangTraiChiTiet> LayTheoIdAsync(int id)
        {
            var tt = await LayHoacBao404Async(id);
            KiemTraChuSoHuu(tt);
            return ChuyenChiTiet(tt);
        }

        // ---------- Thêm ----------

        public async Task<TrangTraiChiTiet> ThemAsync(LuuTrangTraiRequest yc)
        {
            var (idNguoiGoi, laAdmin) = NguoiGoi();

            int chuId;
            if (laAdmin)
            {
                chuId = yc.ChuTrangTraiId
                    ?? throw new NghiepVuException(400, "Vui lòng chọn nông dân chủ trang trại");
                await KiemTraChuHopLeAsync(chuId);
            }
            else
            {
                chuId = idNguoiGoi;   // bỏ qua ChuTrangTraiId nông dân gửi lên
            }

            var ten = yc.Ten.Trim();
            if (await trangTraiRepo.TenDaTonTaiAsync(ten, chuId, null))
                throw new NghiepVuException(409, "Chủ trang trại này đã có trang trại cùng tên");

            var tt = new TrangTrai
            {
                Ten = ten,
                ChuTrangTraiId = chuId,
                DiaChi = ChuanHoa(yc.DiaChi),
                Tinh = ChuanHoa(yc.Tinh),
                DienTichHa = yc.DienTichHa,
                NguoiTao = idNguoiGoi
            };
            var idMoi = await trangTraiRepo.ThemAsync(tt);

            await nhatKy.GhiAsync("THEM_TRANG_TRAI", TenBang, idMoi.ToString(), null, AnhChup(tt));

            return ChuyenChiTiet((await trangTraiRepo.LayTheoIdAsync(idMoi))!);
        }

        // ---------- Sửa ----------

        public async Task CapNhatAsync(int id, LuuTrangTraiRequest yc)
        {
            var (idNguoiGoi, laAdmin) = NguoiGoi();

            var cu = await LayHoacBao404Async(id);
            KiemTraChuSoHuu(cu);   // kiểm tra quyền TRƯỚC, rồi mới kiểm tra dữ liệu

            // Chỉ Admin được đổi chủ; không gửi ChuTrangTraiId thì giữ chủ cũ
            var chuMoi = laAdmin ? (yc.ChuTrangTraiId ?? cu.ChuTrangTraiId) : cu.ChuTrangTraiId;
            if (chuMoi != cu.ChuTrangTraiId)
                await KiemTraChuHopLeAsync(chuMoi);

            var ten = yc.Ten.Trim();
            if (await trangTraiRepo.TenDaTonTaiAsync(ten, chuMoi, id))
                throw new NghiepVuException(409, "Chủ trang trại này đã có trang trại cùng tên");

            var moi = new TrangTrai
            {
                Id = id,
                Ma = cu.Ma,
                Ten = ten,
                ChuTrangTraiId = chuMoi,
                DiaChi = ChuanHoa(yc.DiaChi),
                Tinh = ChuanHoa(yc.Tinh),
                DienTichHa = yc.DienTichHa,
                NguoiCapNhat = idNguoiGoi
            };
            await trangTraiRepo.CapNhatAsync(moi);

            await nhatKy.GhiAsync("SUA_TRANG_TRAI", TenBang, id.ToString(), AnhChup(cu), AnhChup(moi));
        }

        // ---------- Xoá mềm ----------

        public async Task XoaAsync(int id)
        {
            var (idNguoiGoi, _) = NguoiGoi();

            var tt = await LayHoacBao404Async(id);
            KiemTraChuSoHuu(tt);

            if (await trangTraiRepo.CoLoNongSanAsync(id))
                throw new NghiepVuException(409, "Trang trại đã có lô nông sản, không thể xoá");

            await trangTraiRepo.XoaMemAsync(id, idNguoiGoi);
            await nhatKy.GhiAsync("XOA_TRANG_TRAI", TenBang, id.ToString(), AnhChup(tt), null);
        }

        // ---------- Hàm phụ ----------

        // Người gọi lấy từ JWT (đã ký, không giả được)
        private (int Id, bool LaAdmin) NguoiGoi()
        {
            var id = nguoiDung.Id ?? throw new NghiepVuException(401, "Chưa đăng nhập");
            return (id, nguoiDung.VaiTro == VaiTroHeThong.Admin);
        }

        // Tầng phân quyền thứ 2: nông dân chỉ được đụng vào trang trại của mình
        private void KiemTraChuSoHuu(TrangTrai tt)
        {
            var (id, laAdmin) = NguoiGoi();
            if (!laAdmin && tt.ChuTrangTraiId != id)
                throw new NghiepVuException(403, "Bạn chỉ được thao tác trên trang trại của mình");
        }

        // Chủ trang trại phải là tài khoản nông dân còn hoạt động
        private async Task KiemTraChuHopLeAsync(int chuId)
        {
            var tk = await taiKhoanRepo.LayTheoIdAsync(chuId)
                ?? throw new NghiepVuException(400, "Không tìm thấy tài khoản chủ trang trại");
            if (tk.MaVaiTro != VaiTroHeThong.NongDan)
                throw new NghiepVuException(400, "Chủ trang trại phải là tài khoản nông dân");
            if (tk.BiKhoa)
                throw new NghiepVuException(400, "Tài khoản nông dân này đang bị khoá");
        }

        private async Task<TrangTrai> LayHoacBao404Async(int id)
            => await trangTraiRepo.LayTheoIdAsync(id)
               ?? throw new NghiepVuException(404, "Không tìm thấy trang trại");

        private static string? ChuanHoa(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        // Chỉ ghi các trường nghiệp vụ vào nhật ký
        private static object AnhChup(TrangTrai tt) => new
        {
            tt.Ten,
            tt.ChuTrangTraiId,
            tt.DiaChi,
            tt.Tinh,
            tt.DienTichHa
        };

        private static TrangTraiChiTiet ChuyenChiTiet(TrangTrai tt) => new()
        {
            Id = tt.Id,
            Ma = tt.Ma,
            Ten = tt.Ten,
            ChuTrangTraiId = tt.ChuTrangTraiId,
            TenChuTrangTrai = tt.TenChuTrangTrai,
            EmailChuTrangTrai = tt.EmailChuTrangTrai,
            DiaChi = tt.DiaChi,
            Tinh = tt.Tinh,
            DienTichHa = tt.DienTichHa,
            NgayTao = tt.NgayTao,
            NgayCapNhat = tt.NgayCapNhat
        };
    }
}