using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    // Dùng chung cho mọi API danh sách có phân trang
    public class KetQuaPhanTrang<T>
    {
        public IEnumerable<T> DuLieu { get; set; } = [];
        public int Trang { get; set; }
        public int SoDong { get; set; }
        public int TongSoBanGhi { get; set; }
        public int TongSoTrang => SoDong == 0 ? 0 : (int)Math.Ceiling(TongSoBanGhi / (double)SoDong);
    }
}
