using FluentAssertions;
using Orders.Domain.Aggregates.Order;
using Orders.Domain.Aggregates.Order.Events;
using Xunit;

namespace Orders.UnitTests.Domain;

public class OrderTests
{
    private static readonly List<(string ProductId, string ProductName, int Quantity, decimal UnitPrice)> ValidItems =
    [
        ("P1", "Widget", 2, 9.99m),
        ("P2", "Gadget", 1, 19.99m)
    ];

    [Fact]
    public void Create_WithValidData_ReturnsOrderWithPendingStatus()
    {
        var order = Order.Create("CUST-1", ValidItems);

        order.Should().NotBeNull();
        order.Id.Should().NotBeEmpty();
        order.CustomerId.Should().Be("CUST-1");
        order.Status.Should().Be(OrderStatus.Pending);
        order.Items.Should().HaveCount(2);
    }

    [Fact]
    public void Create_WithValidData_RaisesOrderCreatedEvent()
    {
        var order = Order.Create("CUST-1", ValidItems);

        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderCreatedEvent>()
            .Which.CustomerId.Should().Be("CUST-1");
    }

    [Fact]
    public void Create_WithEmptyCustomerId_ThrowsArgumentException()
    {
        var act = () => Order.Create("", ValidItems);
        act.Should().Throw<ArgumentException>().WithParameterName("customerId");
    }

    [Fact]
    public void Create_WithNoItems_ThrowsArgumentException()
    {
        var act = () => Order.Create("CUST-1", []);
        act.Should().Throw<ArgumentException>().WithParameterName("items");
    }

    [Fact]
    public void TotalAmount_CalculatesCorrectly()
    {
        var order = Order.Create("CUST-1", ValidItems);
        order.TotalAmount.Should().Be(2 * 9.99m + 1 * 19.99m);
    }

    [Fact]
    public void Confirm_WhenPending_TransitionsToConfirmed()
    {
        var order = Order.Create("CUST-1", ValidItems);
        order.Confirm();
        order.Status.Should().Be(OrderStatus.Confirmed);
    }

    [Fact]
    public void Ship_WhenConfirmed_TransitionsToShipped()
    {
        var order = Order.Create("CUST-1", ValidItems);
        order.Confirm();
        order.Ship();
        order.Status.Should().Be(OrderStatus.Shipped);
    }

    [Fact]
    public void Ship_WhenPending_ThrowsInvalidOperationException()
    {
        var order = Order.Create("CUST-1", ValidItems);
        var act = () => order.Ship();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Cancel_WhenShipped_ThrowsInvalidOperationException()
    {
        var order = Order.Create("CUST-1", ValidItems);
        order.Confirm();
        order.Ship();
        var act = () => order.Cancel();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Cancel_WhenPending_TransitionsToCancelled()
    {
        var order = Order.Create("CUST-1", ValidItems);
        order.Cancel();
        order.Status.Should().Be(OrderStatus.Cancelled);
    }
}
