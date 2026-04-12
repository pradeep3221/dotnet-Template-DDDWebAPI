using BuildingBlocks.Domain.Base;
using Modules.Orders.Orders.Domain.Aggregates.Order.Events;

namespace Modules.Orders.Orders.Domain.Aggregates.Order;

public sealed class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = [];

    public OrderId OrderId { get; private set; } = null!;
    public string CustomerName { get; private set; } = string.Empty;
    public string ShippingAddress { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public static Order Create(string customerName, string shippingAddress)
    {
        var order = new Order
        {
            OrderId = OrderId.CreateUnique(),
            CustomerName = customerName,
            ShippingAddress = shippingAddress,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        order.RaiseDomainEvent(new OrderCreatedEvent(order.OrderId.Value));
        return order;
    }

    public void AddItem(string productName, int quantity, decimal unitPrice)
    {
        var item = OrderItem.Create(Id, productName, quantity, unitPrice);
        _items.Add(item);
        RecalculateTotal();
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException($"Cannot confirm order in '{Status}' status.");
        Status = OrderStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Ship()
    {
        if (Status != OrderStatus.Confirmed)
            throw new InvalidOperationException($"Cannot ship order in '{Status}' status.");
        Status = OrderStatus.Shipped;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deliver()
    {
        if (Status != OrderStatus.Shipped)
            throw new InvalidOperationException($"Cannot deliver order in '{Status}' status.");
        Status = OrderStatus.Delivered;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Shipped or OrderStatus.Delivered)
            throw new InvalidOperationException($"Cannot cancel order in '{Status}' status.");
        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(string customerName, string shippingAddress)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be updated.");
        CustomerName = customerName;
        ShippingAddress = shippingAddress;
        UpdatedAt = DateTime.UtcNow;
    }

    private void RecalculateTotal() =>
        TotalAmount = _items.Sum(i => i.Quantity * i.UnitPrice);
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}
