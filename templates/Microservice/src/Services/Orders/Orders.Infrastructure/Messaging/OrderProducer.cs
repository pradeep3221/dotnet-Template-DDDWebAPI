using BuildingBlocks.Messaging;
using MassTransit;

namespace Orders.Infrastructure.Messaging;

public class OrderProducer(IPublishEndpoint publishEndpoint) : IEventBus
{
    public async Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : class =>
        await publishEndpoint.Publish(@event, ct);
}
