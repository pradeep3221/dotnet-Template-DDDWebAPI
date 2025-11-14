using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MassTransit;
using Orders.Infrastructure.Messaging;

namespace Orders.API.Endpoints {
    public static class OrderRequestEndpoints {
        public static void MapOrderRequest(this WebApplication app) {
            app.MapPost("/orders/request", async (IRequestClient<OrderRequest> client, Guid orderId, string details) => {
                var response = await client.GetResponse<OrderResponse>(new OrderRequest {
                    OrderId = orderId,
                    Details = details
                });
                return Results.Ok(response.Message);
            });
        }
    }
}
