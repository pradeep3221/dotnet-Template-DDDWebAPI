using Mapster;
using Modules.Orders.Orders.Application.DTOs;
using Modules.Orders.Orders.Domain.Aggregates.Order;

namespace Modules.Orders.Orders.Infrastructure.Mapping;

public static class MapsterConfig
{
    public static void RegisterMappings()
    {
        TypeAdapterConfig<Order, OrderDto>.NewConfig()
            .Map(dest => dest.Status, src => src.Status.ToString());
        TypeAdapterConfig<OrderItem, OrderItemDto>.NewConfig();
    }
}
