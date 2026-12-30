using BLL.Interfaces;
using DAL;
using Model;

namespace BLL
{
    public class GiayChungNhanBusiness(
        IGiayChungNhanRepository repo,
        ILoNongSanBusiness loBusiness,
        ILuuTruTep luuTruTep,
        INhatKyBusiness nhatKy,
        INguoiDungHienTai nguoiDung) : IGiayChungNhanBusiness
    {
        private const string TenBang = "GiayChungNhan";
        private const long DungLuongToiDa = 5 * 1024 * 1024;   // 5 MB

        // Đuôi tệp được nhận → kiểu tệp và mấy byte đầu của tệp thật
        private static readonly Dictionary<string, (string KieuTep, byte[] DauTep)> DinhDangChoPhep = new()
        {
            [".pdf"] = ("application/pdf", [0x25, 0x50, 0x44, 0x46]),   // %PDF
            [".jpg"] = ("image/jpeg", [0xFF, 0xD8, 0xFF]),
            [".jpeg"] = ("image/jpeg", [0xFF, 0xD8, 0xFF]),
            [".png"] = ("image/png", [0x89, 0x50, 0x4E, 0x47])
        };

        // ---------- Xem ----------

        public async Task<IEnumerable<GiayChungNhanChiTiet>> LayTheoLoAsync(int loId)
        {
            await loBusiness.LayTheoIdAsync(loId);   // tự báo 404, 403 nếu không được xem lô
            return (await repo.LayTheoLoAsync(loId)).Select(ChuyenChiTiet);
        }

        public async Task<(Stream NoiDung, string KieuTep)> MoTepAsync(int loId, int id)
        {
            await loBusiness.LayTheoIdAsync(loId);
            var gcn = await LayHoacBao404Async(loId, id);

            var noiDung = luuTruTep.Mo(gcn.DuongDanFile)
                ?? throw new NghiepVuException(404, "Tệp chứng nhận không còn trên máy chủ");
            return (noiDung, DinhDangChoPhep[Path.GetExtension(gcn.DuongDanFile)].KieuTep);
        }

        // ---------- Tải lên ----------

        public async Task<GiayChungNhanChiTiet> ThemAsync(int loId, ThemGiayChungNhanRequest yc, Stream noiDung, string tenTepGoc)
        {
            await KiemTraLoConSuaDuocAsync(loId);

            if (yc.NgayCap > DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)))
                throw new NghiepVuException(400, "Ngày cấp không được ở tương lai");

            var duoiTep = Path.GetExtension(tenTepGoc).ToLowerInvariant();
            KiemTraTep(noiDung, duoiTep);

            var tenTep = await luuTruTep.LuuAsync(noiDung, duoiTep);

            var gcn = new GiayChungNhan
            {
                LoNongSanId = loId,
                Loai = yc.Loai.Trim(),
                SoHieu = ChuanHoa(yc.SoHieu),
                NoiCap = ChuanHoa(yc.NoiCap),
                NgayCap = yc.NgayCap?.ToDateTime(TimeOnly.MinValue),
                DuongDanFile = tenTep,
                NguoiTao = IdNguoiDung()
            };

            int idMoi;
            try
            {
                idMoi = await repo.ThemAsync(gcn);
            }
            catch
            {
                luuTruTep.Xoa(tenTep);   // lưu CSDL lỗi thì xoá tệp, không để lại tệp thừa
                throw;
            }

            await nhatKy.GhiAsync("THEM_CHUNG_NHAN", TenBang, idMoi.ToString(), null, AnhChup(gcn));
            return ChuyenChiTiet((await repo.LayTheoIdAsync(loId, idMoi))!);
        }

        // ---------- Xoá mềm ----------

        public async Task XoaAsync(int loId, int id)
        {
            await KiemTraLoConSuaDuocAsync(loId);
            var gcn = await LayHoacBao404Async(loId, id);

            await repo.XoaMemAsync(id, IdNguoiDung());
            await nhatKy.GhiAsync("XOA_CHUNG_NHAN", TenBang, id.ToString(), AnhChup(gcn), null);
        }

        // ---------- Hàm phụ ----------

        private int IdNguoiDung() => nguoiDung.Id
            ?? throw new NghiepVuException(401, "Chưa đăng nhập");

        private async Task KiemTraLoConSuaDuocAsync(int loId)
        {
            var lo = await loBusiness.LayTheoIdAsync(loId);
            if (lo.TrangThai != TrangThaiLo.DaDangKy)
                throw new NghiepVuException(409, "Lô đã kiểm định nên không thay đổi giấy chứng nhận được nữa");
        }

        private static void KiemTraTep(Stream noiDung, string duoiTep)
        {
            if (!DinhDangChoPhep.TryGetValue(duoiTep, out var dinhDang))
                throw new NghiepVuException(400, "Chỉ nhận tệp PDF, JPG hoặc PNG");
            if (noiDung.Length > DungLuongToiDa)
                throw new NghiepVuException(400, "Tệp tối đa 5 MB");

            // Đọc mấy byte đầu để biết tệp thật, tránh đổi đuôi .exe thành .pdf
            var dau = new byte[dinhDang.DauTep.Length];
            var soByte = noiDung.ReadAtLeast(dau, dau.Length, throwOnEndOfStream: false);
            noiDung.Position = 0;   // quay lại đầu tệp để lát nữa lưu đủ
            if (soByte < dau.Length || !dau.SequenceEqual(dinhDang.DauTep))
                throw new NghiepVuException(400, "Nội dung tệp không đúng định dạng PDF, JPG hoặc PNG");
        }

        private async Task<GiayChungNhan> LayHoacBao404Async(int loId, int id)
            => await repo.LayTheoIdAsync(loId, id)
               ?? throw new NghiepVuException(404, "Không tìm thấy giấy chứng nhận");

        private static string? ChuanHoa(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        // Những trường đưa vào nhật ký
        private static object AnhChup(GiayChungNhan g) => new
        {
            g.LoNongSanId,
            g.Loai,
            g.SoHieu,
            g.NoiCap,
            NgayCap = g.NgayCap?.ToString("dd/MM/yyyy")
        };

        private static GiayChungNhanChiTiet ChuyenChiTiet(GiayChungNhan g) => new()
        {
            Id = g.Id,
            Loai = g.Loai,
            SoHieu = g.SoHieu,
            NoiCap = g.NoiCap,
            NgayCap = g.NgayCap is null ? null : DateOnly.FromDateTime(g.NgayCap.Value),
            DinhDang = Path.GetExtension(g.DuongDanFile).TrimStart('.'),
            NgayTao = g.NgayTao
        };
    }
}