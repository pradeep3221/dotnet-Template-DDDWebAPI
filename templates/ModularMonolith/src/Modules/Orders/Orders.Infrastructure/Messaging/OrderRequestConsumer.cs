using MassTransit;
using System.Threading.Tasks;

namespace Modules.Orders.Orders.Infrastructure.Messaging {
    public class OrderRequest {
        public Guid OrderId { get; set; }
        public string Details { get; set; }
    }

    public class OrderResponse {
        public Guid OrderId { get; set; }
        public bool Success { get; set; }
    }

    public class OrderRequestConsumer : IConsumer<OrderRequest> {
        public async Task Consume(ConsumeContext<OrderRequest> context) {
            // Simulate processing and reply
            await context.RespondAsync(new OrderResponse {
                OrderId = context.Message.OrderId,
                Success = true
            });
        }
    }
}
