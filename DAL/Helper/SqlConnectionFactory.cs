using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL.Helper
{
    public class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
    {
        public IDbConnection CreateConnection() => new SqlConnection(connectionString);
    }
}