using BuildingBlocks.Domain.Base;

namespace Modules.Orders.Orders.Domain.Aggregates.Order;

public sealed class OrderId : ValueObject
{
    public Guid Value { get; }

    public OrderId(Guid value) => Value = value;

    public static OrderId CreateUnique() => new(Guid.NewGuid());

    public static implicit operator Guid(OrderId id) => id.Value;
    public static implicit operator OrderId(Guid id) => new(id);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}
