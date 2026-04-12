using Microsoft.EntityFrameworkCore;
using Modules.Orders.Orders.Domain.Aggregates.Order;

namespace Modules.Orders.Orders.Infrastructure.Persistence;

public class SharedDbContext(DbContextOptions<SharedDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("orders");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SharedDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
