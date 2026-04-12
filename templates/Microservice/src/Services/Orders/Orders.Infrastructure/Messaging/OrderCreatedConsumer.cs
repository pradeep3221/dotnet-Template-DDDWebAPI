using MassTransit;
using Microsoft.Extensions.Logging;
using Orders.Domain.Aggregates.Order.Events;

namespace Orders.Infrastructure.Messaging;

public class OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
    : IConsumer<OrderCreatedEvent>
{
    public Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        logger.LogInformation("Order created: {OrderId} for customer {CustomerId}",
            context.Message.OrderId, context.Message.CustomerId);
        return Task.CompletedTask;
    }
}
