using BuildingBlocks.Messaging;
using MassTransit;

namespace Modules.Orders.Orders.Infrastructure.Messaging;

public class OrderProducer(IPublishEndpoint publishEndpoint) : IIntegrationEventBus
{
    public async Task PublishAsync<T>(T @event, CancellationToken ct = default)
        where T : class
    {
        await publishEndpoint.Publish(@event, ct);
    }
}
