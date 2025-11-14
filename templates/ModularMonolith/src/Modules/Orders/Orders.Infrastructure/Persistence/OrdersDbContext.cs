using Microsoft.EntityFrameworkCore;

namespace Modules.Orders.Orders.Infrastructure.Persistence {
    public class OrdersDbContext : DbContext {
        public DbSet<Order> Orders { get; set; }
    }
}
