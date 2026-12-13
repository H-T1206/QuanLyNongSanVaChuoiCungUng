using StackExchange.Redis;

namespace DAL
{
    public class MaDatLaiMatKhauRepository(IConnectionMultiplexer redis) : IMaDatLaiMatKhauRepository
    {
        private const string TienTo = "dat-lai-mat-khau:";

        public async Task LuuAsync(string maBam, int taiKhoanId, TimeSpan thoiHan)
        {
            // Key tự biến mất sau thoiHan (TTL của Redis)
            await redis.GetDatabase().StringSetAsync(TienTo + maBam, taiKhoanId, thoiHan);
        }

        public async Task<int?> LayVaXoaAsync(string maBam)
        {
            // GETDEL: lấy và xoá trong 1 lệnh, 2 request cùng lúc không dùng được cùng 1 mã
            var giaTri = await redis.GetDatabase().StringGetDeleteAsync(TienTo + maBam);
            return giaTri.HasValue ? (int)giaTri : null;
        }
    }
}