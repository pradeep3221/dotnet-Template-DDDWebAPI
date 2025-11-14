using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Modules.Orders.Orders.Infrastructure.Messaging;

namespace Modules.Orders.Orders.API.Endpoints {
    public static class OrderMessagingEndpoints {
        public static void MapOrderMessaging(this WebApplication app) {
            app.MapPost("/orders/publish", async (OrderProducer producer, Guid orderId) => {
                await producer.PublishOrderCreatedAsync(orderId);
                return Results.Accepted();
            });
        }
    }
}
