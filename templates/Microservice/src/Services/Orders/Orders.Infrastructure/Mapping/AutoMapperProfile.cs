using AutoMapper;
using Orders.Application.DTOs;
using Orders.Domain.Aggregates.Order;

namespace Orders.Infrastructure.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));
        CreateMap<OrderItem, OrderItemDto>();
    }
}
