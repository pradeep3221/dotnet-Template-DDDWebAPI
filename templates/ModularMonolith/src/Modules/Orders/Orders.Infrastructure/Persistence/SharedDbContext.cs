using Microsoft.EntityFrameworkCore;

namespace Modules.Orders.Orders.Infrastructure.Persistence {
    public class SharedDbContext : DbContext {
        public DbSet<Order> Orders { get; set; }
        // Add DbSets for other modules as needed
    }
}
