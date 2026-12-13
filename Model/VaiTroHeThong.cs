using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public static class VaiTroHeThong
    {
        public const string Admin = "ADMIN";
        public const string NongDan = "NONG_DAN";
        public const string DaiLy = "DAI_LY";
        public const string SieuThi = "SIEU_THI";

        // Mã vai trò → Id trong bảng VaiTro
        public static readonly IReadOnlyDictionary<string, byte> LayId = new Dictionary<string, byte>
        {
            [Admin] = 1,
            [NongDan] = 2,
            [DaiLy] = 3,
            [SieuThi] = 4
        };
    }
}
