using Dapper;
using DAL.Helper;
using Model;

namespace DAL
{
    public class GiayChungNhanRepository(IDbConnectionFactory db) : IGiayChungNhanRepository
    {
        private const string Chon = @"
            SELECT Id, LoNongSanId, Loai, SoHieu, NoiCap, NgayCap, DuongDanFile, NgayTao, NguoiTao
            FROM GiayChungNhan
            WHERE DaXoa = 0 AND LoNongSanId = @LoId";

        public async Task<IEnumerable<GiayChungNhan>> LayTheoLoAsync(int loId)
        {
            using var conn = db.CreateConnection();
            return await conn.QueryAsync<GiayChungNhan>(Chon + " ORDER BY Id", new { LoId = loId });
        }

        public async Task<GiayChungNhan?> LayTheoIdAsync(int loId, int id)
        {
            using var conn = db.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<GiayChungNhan>(
                Chon + " AND Id = @Id", new { LoId = loId, Id = id });
        }

        public async Task<int> ThemAsync(GiayChungNhan gcn)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                INSERT INTO GiayChungNhan (LoNongSanId, Loai, SoHieu, NoiCap, NgayCap, DuongDanFile, NguoiTao)
                VALUES (@LoNongSanId, @Loai, @SoHieu, @NoiCap, @NgayCap, @DuongDanFile, @NguoiTao);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await conn.ExecuteScalarAsync<int>(sql, new
            {
                gcn.LoNongSanId,
                gcn.Loai,
                gcn.SoHieu,
                gcn.NoiCap,
                gcn.NgayCap,
                gcn.DuongDanFile,
                gcn.NguoiTao
            });
        }

        public async Task XoaMemAsync(int id, int nguoiXoa)
        {
            using var conn = db.CreateConnection();
            const string sql = @"
                UPDATE GiayChungNhan
                SET DaXoa = 1, NgayCapNhat = SYSUTCDATETIME(), NguoiCapNhat = @NguoiXoa
                WHERE Id = @Id AND DaXoa = 0";
            await conn.ExecuteAsync(sql, new { Id = id, NguoiXoa = nguoiXoa });
        }
    }
}