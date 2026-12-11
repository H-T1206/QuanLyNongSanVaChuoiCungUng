using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    public class VaiTroRepository(IDbConnectionFactory db) : IVaiTroRepository
    {
        public async Task<IReadOnlyList<VaiTro>> LayTatCaAsync()
        {
            using var conn = db.CreateConnection();
            const string sql = "SELECT Id, Ma, Ten FROM VaiTro ORDER BY Id";
            var rows = await conn.QueryAsync<VaiTro>(sql);
            return rows.ToList();
        }
    }
}