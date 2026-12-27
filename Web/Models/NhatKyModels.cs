using System.Text.Json;

namespace Web.Models
{
    // Một dòng nhật ký API trả về
    public class NhatKyDong
    {
        public long Id { get; set; }
        public int? TaiKhoanId { get; set; }
        public string? EmailNguoiThaoTac { get; set; }
        public string HanhDong { get; set; } = "";
        public string? TenBang { get; set; }
        public string? IdBanGhi { get; set; }
        public string? GiaTriCu { get; set; }
        public string? GiaTriMoi { get; set; }
        public string? DiaChiIP { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class TimKiemNhatKyViewModel
    {
        public string? TenBang { get; set; }
        public string? IdBanGhi { get; set; }
        public int Trang { get; set; } = 1;
    }

    public class DanhSachNhatKyViewModel
    {
        public TimKiemNhatKyViewModel DieuKien { get; set; } = new();
        public KetQuaPhanTrang<NhatKyDong> KetQua { get; set; } = new();
    }

    // Đổi mã trong nhật ký thành chữ dễ đọc
    public static class NhatKyHienThi
    {
        public static readonly Dictionary<string, string> TenHanhDong = new()
        {
            ["TAO_TAI_KHOAN"] = "Tạo tài khoản",
            ["KHOA_TAI_KHOAN"] = "Khoá tài khoản",
            ["MO_KHOA_TAI_KHOAN"] = "Mở khoá tài khoản",
            ["DOI_VAI_TRO"] = "Đổi vai trò",
            ["THEM_SAN_PHAM"] = "Thêm sản phẩm",
            ["SUA_SAN_PHAM"] = "Sửa sản phẩm",
            ["XOA_SAN_PHAM"] = "Xoá sản phẩm"
        };

        public static readonly Dictionary<string, string> TenBang = new()
        {
            ["TaiKhoan"] = "Tài khoản",
            ["SanPham"] = "Sản phẩm"
        };

        public static string LayTenHanhDong(string ma) => TenHanhDong.TryGetValue(ma, out var t) ? t : ma;
        public static string LayTenBang(string? ma) => ma is not null && TenBang.TryGetValue(ma, out var t) ? t : ma ?? "";

        // Màu nhãn: thêm = xanh lá, sửa = vàng, xoá/khoá = đỏ
        public static string MauHanhDong(string ma) => ma switch
        {
            "TAO_TAI_KHOAN" or "THEM_SAN_PHAM" => "bg-success",
            "KHOA_TAI_KHOAN" or "XOA_SAN_PHAM" => "bg-danger",
            "MO_KHOA_TAI_KHOAN" => "bg-primary",
            "DOI_VAI_TRO" or "SUA_SAN_PHAM" => "bg-warning text-dark",
            _ => "bg-secondary"
        };

        // {"Ten":"Hành lá","SoNgayBaoQuan":5}  →  "Tên: Hành lá, Số ngày bảo quản: 5"
        public static string DocGiaTri(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return "";
            try
            {
                using var doc = JsonDocument.Parse(json);
                var phan = new List<string>();
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    var giaTri = p.Value.ValueKind switch
                    {
                        JsonValueKind.True => "Có",
                        JsonValueKind.False => "Không",
                        JsonValueKind.Null => "(trống)",
                        JsonValueKind.String => VaiTroHienThi.LayTen(p.Value.GetString() ?? ""),
                        _ => p.Value.ToString()
                    };
                    var tenTruong = p.Name switch
                    {
                        "BiKhoa" => "Bị khoá",
                        "VaiTro" => "Vai trò",
                        "HoTen" => "Họ tên",
                        "Ma" => "Mã",
                        "Ten" => "Tên",
                        "NhomSanPham" => "Nhóm",
                        "DonViTinh" => "Đơn vị tính",
                        "SoNgayBaoQuan" => "Số ngày bảo quản",
                        _ => p.Name
                    };
                    phan.Add($"{tenTruong}: {giaTri}");
                }
                return string.Join(", ", phan);
            }
            catch (JsonException)
            {
                return json;   // không phải JSON thì hiện nguyên văn
            }
        }
    }
}