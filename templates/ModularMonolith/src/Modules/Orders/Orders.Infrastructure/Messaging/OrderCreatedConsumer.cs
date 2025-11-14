using MassTransit;
using Microsoft.Extensions.Logging;

namespace Modules.Orders.Orders.Infrastructure.Messaging {
    public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent> {
        private readonly ILogger<OrderCreatedConsumer> _logger;
        public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger) {
            _logger = logger;
        }
        public async Task Consume(ConsumeContext<OrderCreatedEvent> context) {
            _logger.LogInformation($"Order created: {context.Message.OrderId}");
            // Handle event
            await Task.CompletedTask;
        }
    }
}
