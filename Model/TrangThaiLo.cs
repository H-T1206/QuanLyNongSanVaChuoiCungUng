namespace Model
{
    // Các trạng thái của lô, khớp với ràng buộc CK_LoNongSan_TrangThai trong CSDL
    public static class TrangThaiLo
    {
        public const string DaDangKy = "DA_DANG_KY";
        public const string DaKiemDinh = "DA_KIEM_DINH";
        public const string TrongKho = "TRONG_KHO";
        public const string DangVanChuyen = "DANG_VAN_CHUYEN";
        public const string TaiSieuThi = "TAI_SIEU_THI";
        public const string BiKhoa = "BI_KHOA";      // kiểm định không đạt
        public const string HetHan = "HET_HAN";
    }
}