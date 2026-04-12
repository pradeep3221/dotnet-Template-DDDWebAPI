namespace Orders.Application.DTOs;

public sealed record OrderDto(
    Guid Id,
    string CustomerId,
    DateTime OrderDate,
    string Status,
    decimal TotalAmount,
    List<OrderItemDto> Items)
{
    public static OrderDto FromOrder(Domain.Aggregates.Order.Order order) => new(
        order.Id,
        order.CustomerId,
        order.OrderDate,
        order.Status.ToString(),
        order.TotalAmount,
        order.Items.Select(i => new OrderItemDto(
            i.Id, i.ProductId, i.ProductName, i.Quantity, i.UnitPrice, i.TotalPrice)).ToList());
}

public sealed record OrderItemDto(
    Guid Id,
    string ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice);
