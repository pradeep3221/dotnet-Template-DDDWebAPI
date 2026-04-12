using FluentAssertions;
using Modules.Orders.Orders.Domain.Aggregates.Order;
using Modules.Orders.Orders.Domain.Aggregates.Order.Events;
using Xunit;

namespace ModularMonolith.UnitTests.Orders.Domain;

public class OrderTests
{
    [Fact]
    public void Create_Should_Raise_OrderCreatedEvent()
    {
        var order = Order.Create("Customer", "Address");

        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderCreatedEvent>();
    }

    [Fact]
    public void Create_With_Empty_Name_Should_Produce_Valid_Order()
    {
        // Domain allows empty - validation is at Application layer
        var order = Order.Create(string.Empty, "Address");
        order.Should().NotBeNull();
    }

    [Fact]
    public void Update_Should_Only_Work_When_Pending()
    {
        var order = Order.Create("Old", "Old Address");
        order.Update("New", "New Address");

        order.CustomerName.Should().Be("New");
    }

    [Fact]
    public void Update_Should_Fail_When_Confirmed()
    {
        var order = Order.Create("Test", "Address");
        order.Confirm();

        var act = () => order.Update("New", "New Address");
        act.Should().Throw<InvalidOperationException>();
    }
}
