using System.Text.Json;
using BuildingBlocks.Infrastructure.Outbox;

namespace Orders.Infrastructure.Outbox;

public static class OrderOutboxMessageFactory
{
    public static OutboxMessage Create<T>(T domainEvent) where T : class => new()
    {
        Type = typeof(T).FullName ?? typeof(T).Name,
        Content = JsonSerializer.Serialize(domainEvent)
    };
}
