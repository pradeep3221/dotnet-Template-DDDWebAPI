using Orders.Domain.Aggregates.Order;

namespace Orders.Domain.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
    void Update(Order order);
    void Remove(Order order);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
