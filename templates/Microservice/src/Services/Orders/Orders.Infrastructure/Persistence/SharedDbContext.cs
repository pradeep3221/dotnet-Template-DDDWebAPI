using Microsoft.EntityFrameworkCore;

namespace Orders.Infrastructure.Persistence {
    public class SharedDbContext : DbContext {
        public DbSet<Order> Orders { get; set; }
        // Add DbSets for other modules/services as needed
    }
}
