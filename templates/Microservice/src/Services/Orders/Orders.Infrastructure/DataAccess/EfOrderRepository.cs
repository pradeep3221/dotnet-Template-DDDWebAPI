using Microsoft.EntityFrameworkCore;

namespace Orders.Infrastructure.DataAccess {
    public class EfOrderRepository {
        private readonly OrdersDbContext _db;
        public EfOrderRepository(OrdersDbContext db) { _db = db; }
        // Sample EF Core methods
    }
}
