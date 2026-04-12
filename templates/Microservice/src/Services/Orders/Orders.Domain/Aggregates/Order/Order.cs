using BuildingBlocks.Domain;
using Orders.Domain.Aggregates.Order.Events;

namespace Orders.Domain.Aggregates.Order;

public sealed class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = [];

    public string CustomerId { get; private set; } = string.Empty;
    public DateTime OrderDate { get; private set; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
    public decimal TotalAmount => _items.Sum(i => i.TotalPrice);

    private Order() { } // EF Core

    public static Order Create(
        string customerId,
        List<(string ProductId, string ProductName, int Quantity, decimal UnitPrice)> items)
    {
        if (string.IsNullOrWhiteSpace(customerId))
            throw new ArgumentException("Customer ID is required.", nameof(customerId));
        if (items is null || items.Count == 0)
            throw new ArgumentException("At least one item is required.", nameof(items));

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending
        };

        foreach (var (productId, productName, quantity, unitPrice) in items)
            order._items.Add(OrderItem.Create(order.Id, productId, productName, quantity, unitPrice));

        order.RaiseDomainEvent(new OrderCreatedEvent(order.Id, customerId));
        return order;
    }

    public void AddItem(string productId, string productName, int quantity, decimal unitPrice) =>
        _items.Add(OrderItem.Create(Id, productId, productName, quantity, unitPrice));

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be confirmed.");
        Status = OrderStatus.Confirmed;
    }

    public void Ship()
    {
        if (Status != OrderStatus.Confirmed)
            throw new InvalidOperationException("Only confirmed orders can be shipped.");
        Status = OrderStatus.Shipped;
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Shipped or OrderStatus.Delivered)
            throw new InvalidOperationException("Cannot cancel a shipped or delivered order.");
        Status = OrderStatus.Cancelled;
    }
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}
