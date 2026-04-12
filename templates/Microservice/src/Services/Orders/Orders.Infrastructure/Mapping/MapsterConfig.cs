using Mapster;
using Orders.Application.DTOs;
using Orders.Domain.Aggregates.Order;

namespace Orders.Infrastructure.Mapping;

public static class MapsterConfig
{
    public static void RegisterMappings()
    {
        TypeAdapterConfig<Order, OrderDto>.NewConfig()
            .Map(d => d.Status, s => s.Status.ToString());
        TypeAdapterConfig<OrderItem, OrderItemDto>.NewConfig();
    }
}
