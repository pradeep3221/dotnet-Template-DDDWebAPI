using FluentAssertions;
using Modules.Orders.Orders.Domain.Aggregates.Order;
using Xunit;

namespace ModularMonolith.UnitTests.Orders;

public class OrderTests
{
    [Fact]
    public void Create_Should_Return_Pending_Order()
    {
        var order = Order.Create("John Doe", "123 Main St");

        order.CustomerName.Should().Be("John Doe");
        order.Status.Should().Be(OrderStatus.Pending);
        order.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void AddItem_Should_Update_TotalAmount()
    {
        var order = Order.Create("Jane", "456 Elm St");
        order.AddItem("Widget", 2, 10.00m);

        order.TotalAmount.Should().Be(20.00m);
        order.Items.Should().HaveCount(1);
    }

    [Fact]
    public void Confirm_Should_Transition_From_Pending()
    {
        var order = Order.Create("Test", "Address");
        order.Confirm();

        order.Status.Should().Be(OrderStatus.Confirmed);
    }

    [Fact]
    public void Ship_Should_Require_Confirmed_Status()
    {
        var order = Order.Create("Test", "Address");

        var act = () => order.Ship();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Cancel_Should_Not_Allow_After_Shipped()
    {
        var order = Order.Create("Test", "Address");
        order.Confirm();
        order.Ship();

        var act = () => order.Cancel();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Full_Lifecycle_Pending_To_Delivered()
    {
        var order = Order.Create("Test", "Address");
        order.Confirm();
        order.Ship();
        order.Deliver();

        order.Status.Should().Be(OrderStatus.Delivered);
    }
}
