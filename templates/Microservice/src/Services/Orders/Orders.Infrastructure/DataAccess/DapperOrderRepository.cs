using Dapper;
using System.Data;

namespace Orders.Infrastructure.DataAccess {
    public class DapperOrderRepository {
        private readonly IDbConnection _conn;
        public DapperOrderRepository(IDbConnection conn) { _conn = conn; }
        // Sample Dapper methods
    }
}
