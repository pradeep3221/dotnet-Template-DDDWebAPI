using AutoMapper;
using Modules.Orders.Orders.Application.DTOs;
using Modules.Orders.Orders.Domain.Aggregates.Order;

namespace Modules.Orders.Orders.Infrastructure.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForCtorParam("Id", opt => opt.MapFrom(o => o.Id))
            .ForCtorParam("Status", opt => opt.MapFrom(o => o.Status.ToString()));
        CreateMap<OrderItem, OrderItemDto>();
    }
}
