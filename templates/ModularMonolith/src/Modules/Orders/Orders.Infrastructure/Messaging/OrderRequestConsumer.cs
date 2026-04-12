using MassTransit;

namespace Modules.Orders.Orders.Infrastructure.Messaging;

public record OrderRequest(Guid OrderId, string Details);
public record OrderResponse(Guid OrderId, bool Success);

public class OrderRequestConsumer : IConsumer<OrderRequest>
{
    public async Task Consume(ConsumeContext<OrderRequest> context)
    {
        await context.RespondAsync(new OrderResponse(context.Message.OrderId, true));
    }
}
