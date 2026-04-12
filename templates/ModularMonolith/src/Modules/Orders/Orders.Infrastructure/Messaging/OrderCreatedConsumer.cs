using MassTransit;
using Microsoft.Extensions.Logging;

namespace Modules.Orders.Orders.Infrastructure.Messaging;

public class OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
    : IConsumer<OrderCreatedIntegrationEvent>
{
    public Task Consume(ConsumeContext<OrderCreatedIntegrationEvent> context)
    {
        logger.LogInformation("Order created event received: {OrderId}", context.Message.OrderId);
        return Task.CompletedTask;
    }
}
