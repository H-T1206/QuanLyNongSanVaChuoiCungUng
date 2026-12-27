using System.Text.Json;
using StackExchange.Redis;

namespace DAL
{
    // Redis lỗi hoặc chưa bật thì bỏ qua cache, hệ thống vẫn chạy bằng SQL
    public class BoNhoDemRedis(IConnectionMultiplexer redis) : IBoNhoDem
    {
        private const string TienTo = "cache:";

        public async Task<T?> LayAsync<T>(string khoa)
        {
            try
            {
                var giaTri = await redis.GetDatabase().StringGetAsync(TienTo + khoa);
                return giaTri.HasValue ? JsonSerializer.Deserialize<T>(giaTri.ToString()) : default;
            }
            catch (Exception ex) when (ex is RedisException or TimeoutException)
            {
                return default;   // coi như chưa có cache → nơi gọi sẽ đọc SQL
            }
        }

        public async Task LuuAsync<T>(string khoa, T giaTri, TimeSpan thoiHan)
        {
            try
            {
                await redis.GetDatabase().StringSetAsync(TienTo + khoa, JsonSerializer.Serialize(giaTri), thoiHan);
            }
            catch (Exception ex) when (ex is RedisException or TimeoutException) { }
        }

        public async Task XoaAsync(string khoa)
        {
            try
            {
                await redis.GetDatabase().KeyDeleteAsync(TienTo + khoa);
            }
            catch (Exception ex) when (ex is RedisException or TimeoutException) { }
        }
    }
}