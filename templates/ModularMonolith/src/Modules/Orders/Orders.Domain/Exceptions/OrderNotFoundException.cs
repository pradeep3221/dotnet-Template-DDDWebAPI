namespace Modules.Orders.Orders.Domain.Exceptions;

public sealed class OrderNotFoundException(Guid orderId)
    : Exception($"Order with id '{orderId}' was not found.")
{
    public Guid OrderId { get; } = orderId;
}
