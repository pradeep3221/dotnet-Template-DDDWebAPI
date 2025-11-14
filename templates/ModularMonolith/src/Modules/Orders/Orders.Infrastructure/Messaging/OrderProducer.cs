using MassTransit;

namespace Modules.Orders.Orders.Infrastructure.Messaging {
    public class OrderProducer {
        private readonly IPublishEndpoint _publishEndpoint;
        public OrderProducer(IPublishEndpoint publishEndpoint) {
            _publishEndpoint = publishEndpoint;
        }
        public async Task PublishOrderCreatedAsync(Guid orderId) {
            await _publishEndpoint.Publish(new OrderCreatedEvent { OrderId = orderId });
        }
    }
    public class OrderCreatedEvent {
        public Guid OrderId { get; set; }
    }
}
