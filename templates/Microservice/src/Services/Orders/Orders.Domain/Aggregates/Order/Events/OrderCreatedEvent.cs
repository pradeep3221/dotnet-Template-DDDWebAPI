using BuildingBlocks.Domain.Abstractions;

namespace Orders.Domain.Aggregates.Order.Events;

public sealed record OrderCreatedEvent(Guid OrderId, string CustomerId) : IDomainEvent;
