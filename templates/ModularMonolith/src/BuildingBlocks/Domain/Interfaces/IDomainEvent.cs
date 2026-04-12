using MediatR;

namespace BuildingBlocks.Domain.Interfaces;

public interface IDomainEvent : INotification
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}
