using Microsoft.EntityFrameworkCore;
using Orders.Domain.Aggregates.Order;

namespace Orders.Infrastructure.Persistence;

public class SharedDbContext(DbContextOptions<SharedDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SharedDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
