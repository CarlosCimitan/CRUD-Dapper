using Microsoft.Data.SqlClient;
using System.Data;

namespace CRUDDapper.Data
{
    public class DapperContext
    {
        private readonly string _connectionString;

        public DapperContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IDbConnection createConnection() => new SqlConnection(_connectionString);
    }
}
