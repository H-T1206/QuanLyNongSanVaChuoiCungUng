using System.Data;

namespace DAL.Helper
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}