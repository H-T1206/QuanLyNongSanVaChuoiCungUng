using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    public class TokenLamMoiRepository(IDbConnectionFactory db) : ITokenLamMoiRepository
    {
        private const string SqlThem = @"
            INSERT INTO TokenLamMoi (TaiKhoanId, TokenBam, HetHanLuc)
            VALUES (@TaiKhoanId, @TokenBam, @HetHanLuc);";

        public async Task ThemAsync(TokenLamMoi token)
        {
            using var conn = db.CreateConnection();
            await conn.ExecuteAsync(SqlThem, token);
        }

        public async Task<TokenLamMoi?> LayTheoBamAsync(string tokenBam)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                SELECT Id, TaiKhoanId, TokenBam, HetHanLuc, NgayTao, ThuHoiLuc, TokenThayThe
                FROM TokenLamMoi WHERE TokenBam = @TokenBam";
            return await conn.QuerySingleOrDefaultAsync<TokenLamMoi>(sql, new { TokenBam = tokenBam });
        }

        // Thu hồi token cũ và thêm token mới trong CÙNG một transaction
        public async Task<bool> DoiTokenAsync(long idTokenCu, TokenLamMoi tokenMoi)
        {
            using var conn = db.CreateConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            var soDong = await conn.ExecuteAsync(@"
                UPDATE TokenLamMoi SET ThuHoiLuc = SYSUTCDATETIME(), TokenThayThe = @TokenThayThe
                WHERE Id = @Id AND ThuHoiLuc IS NULL",
                new { Id = idTokenCu, TokenThayThe = tokenMoi.TokenBam }, tx);

            if (soDong == 0)
            {
                tx.Rollback();
                return false;
            }

            await conn.ExecuteAsync(SqlThem, tokenMoi, tx);
            tx.Commit();
            return true;
        }

        public async Task ThuHoiAsync(long id)
        {
            using var conn = db.CreateConnection();
            await conn.ExecuteAsync(
                "UPDATE TokenLamMoi SET ThuHoiLuc = SYSUTCDATETIME() WHERE Id = @Id AND ThuHoiLuc IS NULL",
                new { Id = id });
        }

        public async Task ThuHoiTatCaAsync(int taiKhoanId)
        {
            using var conn = db.CreateConnection();
            await conn.ExecuteAsync(
                "UPDATE TokenLamMoi SET ThuHoiLuc = SYSUTCDATETIME() WHERE TaiKhoanId = @TaiKhoanId AND ThuHoiLuc IS NULL",
                new { TaiKhoanId = taiKhoanId });
        }
    }
}