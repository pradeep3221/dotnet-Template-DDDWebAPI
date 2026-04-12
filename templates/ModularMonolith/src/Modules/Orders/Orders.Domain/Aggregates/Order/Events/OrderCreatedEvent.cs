using BuildingBlocks.Domain.Interfaces;

namespace Modules.Orders.Orders.Domain.Aggregates.Order.Events;

public sealed record OrderCreatedEvent(Guid OrderId) : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
