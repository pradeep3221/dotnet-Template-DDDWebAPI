using NUnit.Framework;
using Orders.Domain.Aggregates.Order;

namespace Orders.UnitTests;

[TestFixture]
public class OrderTestsNUnit
{
    [Test]
    public void Create_WithValidData_ReturnsOrder()
    {
        var order = Order.Create("CUST-1",
            [("P1", "Widget", 2, 9.99m)]);

        Assert.That(order, Is.Not.Null);
        Assert.That(order.CustomerId, Is.EqualTo("CUST-1"));
        Assert.That(order.Status, Is.EqualTo(OrderStatus.Pending));
        Assert.That(order.Items, Has.Count.EqualTo(1));
        Assert.That(order.TotalAmount, Is.EqualTo(19.98m));
    }

    [Test]
    public void Confirm_Ship_TransitionsCorrectly()
    {
        var order = Order.Create("CUST-1", [("P1", "Widget", 1, 5m)]);
        order.Confirm();
        order.Ship();
        Assert.That(order.Status, Is.EqualTo(OrderStatus.Shipped));
    }

    [Test]
    public void Cancel_WhenShipped_Throws()
    {
        var order = Order.Create("CUST-1", [("P1", "Widget", 1, 5m)]);
        order.Confirm();
        order.Ship();
        Assert.Throws<InvalidOperationException>(() => order.Cancel());
    }
}
