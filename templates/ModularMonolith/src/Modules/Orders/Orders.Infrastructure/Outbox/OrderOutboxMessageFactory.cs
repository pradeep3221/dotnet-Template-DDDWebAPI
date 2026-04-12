using System.Text.Json;
using BuildingBlocks.Infrastructure.Outbox;

namespace Modules.Orders.Orders.Infrastructure.Outbox;

public static class OrderOutboxMessageFactory
{
    public static OutboxMessage Create<T>(T domainEvent) where T : class => new()
    {
        Id = Guid.NewGuid(),
        Type = typeof(T).FullName!,
        Content = JsonSerializer.Serialize(domainEvent),
        OccurredOnUtc = DateTime.UtcNow
    };
}
