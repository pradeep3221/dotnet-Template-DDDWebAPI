using FluentAssertions;
using Orders.Domain.Aggregates.Order;
using Xunit;

namespace Orders.UnitTests;

public class OrderTests
{
    [Fact]
    public void Create_WithValidData_ReturnsOrder()
    {
        var order = Order.Create("CUST-1",
            [("P1", "Widget", 2, 9.99m)]);

        order.Should().NotBeNull();
        order.CustomerId.Should().Be("CUST-1");
        order.Status.Should().Be(OrderStatus.Pending);
        order.Items.Should().HaveCount(1);
        order.TotalAmount.Should().Be(19.98m);
    }

    [Fact]
    public void Confirm_Ship_TransitionsCorrectly()
    {
        var order = Order.Create("CUST-1", [("P1", "Widget", 1, 5m)]);
        order.Confirm();
        order.Ship();
        order.Status.Should().Be(OrderStatus.Shipped);
    }

    [Fact]
    public void Cancel_WhenShipped_Throws()
    {
        var order = Order.Create("CUST-1", [("P1", "Widget", 1, 5m)]);
        order.Confirm();
        order.Ship();
        var act = () => order.Cancel();
        act.Should().Throw<InvalidOperationException>();
    }
}
