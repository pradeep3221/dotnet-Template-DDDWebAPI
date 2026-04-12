using Modules.Orders.Orders.Domain.Aggregates.Order;

namespace Modules.Orders.Orders.Domain.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
    void Update(Order order);
    void Remove(Order order);
    Task SaveChangesAsync(CancellationToken ct = default);
}
