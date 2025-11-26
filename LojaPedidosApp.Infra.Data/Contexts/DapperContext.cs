using Microsoft.Data.SqlClient;
using System.Data;
namespace LojaPedidosApp.Infra.Data.Contexts
{
    public class DapperContext
    {
        private readonly string _cs;
        public DapperContext(string connectionString) => _cs = connectionString;

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_cs);
        }
    }
}
