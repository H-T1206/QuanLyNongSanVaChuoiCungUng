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
            ["DOI_VAI_TRO"] = "Đổi vai trò"
        };

        public static readonly Dictionary<string, string> TenBang = new()
        {
            ["TaiKhoan"] = "Tài khoản"
        };

        public static string LayTenHanhDong(string ma) => TenHanhDong.TryGetValue(ma, out var t) ? t : ma;
        public static string LayTenBang(string? ma) => ma is not null && TenBang.TryGetValue(ma, out var t) ? t : ma ?? "";

        // Màu nhãn theo loại hành động
        public static string MauHanhDong(string ma) => ma switch
        {
            "TAO_TAI_KHOAN" => "bg-success",
            "KHOA_TAI_KHOAN" => "bg-danger",
            "MO_KHOA_TAI_KHOAN" => "bg-primary",
            "DOI_VAI_TRO" => "bg-warning text-dark",
            _ => "bg-secondary"
        };

        // {"BiKhoa":false,"VaiTro":"DAI_LY"}  →  "Bị khoá: Không, Vai trò: Đại lý"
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
                        JsonValueKind.String => VaiTroHienThi.LayTen(p.Value.GetString() ?? ""),
                        _ => p.Value.ToString()
                    };
                    var tenTruong = p.Name switch
                    {
                        "BiKhoa" => "Bị khoá",
                        "VaiTro" => "Vai trò",
                        "HoTen" => "Họ tên",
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