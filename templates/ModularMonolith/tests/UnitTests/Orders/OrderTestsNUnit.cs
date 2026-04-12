using FluentAssertions;
using Modules.Orders.Orders.Domain.Aggregates.Order;
using NUnit.Framework;

namespace ModularMonolith.UnitTests.Orders;

[TestFixture]
public class OrderTestsNUnit
{
    [Test]
    public void Create_Should_Return_Pending_Order()
    {
        var order = Order.Create("John Doe", "123 Main St");

        order.CustomerName.Should().Be("John Doe");
        order.Status.Should().Be(OrderStatus.Pending);
    }

    [Test]
    public void AddItem_Should_Update_TotalAmount()
    {
        var order = Order.Create("Jane", "456 Elm St");
        order.AddItem("Widget", 2, 10.00m);

        order.TotalAmount.Should().Be(20.00m);
    }

    [Test]
    public void Confirm_Then_Ship_Should_Succeed()
    {
        var order = Order.Create("Test", "Address");
        order.Confirm();
        order.Ship();

        order.Status.Should().Be(OrderStatus.Shipped);
    }
}
