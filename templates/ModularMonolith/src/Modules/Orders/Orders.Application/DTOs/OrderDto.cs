using Modules.Orders.Orders.Domain.Aggregates.Order;

namespace Modules.Orders.Orders.Application.DTOs;

public sealed record OrderDto(
    Guid Id,
    string CustomerName,
    string ShippingAddress,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyCollection<OrderItemDto> Items)
{
    public static OrderDto FromOrder(Order order) => new(
        order.Id,
        order.CustomerName,
        order.ShippingAddress,
        order.Status.ToString(),
        order.TotalAmount,
        order.CreatedAt,
        order.UpdatedAt,
        order.Items.Select(i => new OrderItemDto(
            i.Id, i.ProductName, i.Quantity, i.UnitPrice)).ToList());
}

public sealed record OrderItemDto(
    Guid Id,
    string ProductName,
    int Quantity,
    decimal UnitPrice);

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNext => Page < TotalPages;
    public bool HasPrevious => Page > 1;
}
