using Orders.Domain.Aggregates.Order;

namespace Orders.Application.Abstractions;

/// <summary>
/// Application port extending the domain repository with query capabilities.
/// </summary>
public interface IOrderRepository : Domain.Repositories.IOrderRepository
{
    Task<(List<Order> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? status = null, CancellationToken ct = default);
}
