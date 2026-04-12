using Microsoft.EntityFrameworkCore;
using Modules.Orders.Orders.Domain.Aggregates.Order;
using Modules.Orders.Orders.Domain.Repositories;
using Modules.Orders.Orders.Infrastructure.Persistence;

namespace Modules.Orders.Orders.Infrastructure.DataAccess;

public sealed class EfOrderRepository(OrdersDbContext db) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default) =>
        await db.Orders.Include(o => o.Items).AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await db.Orders.AddAsync(order, ct);

    public void Update(Order order) => db.Orders.Update(order);
    public void Remove(Order order) => db.Orders.Remove(order);

    public async Task SaveChangesAsync(CancellationToken ct = default) =>
        await db.SaveChangesAsync(ct);
}
