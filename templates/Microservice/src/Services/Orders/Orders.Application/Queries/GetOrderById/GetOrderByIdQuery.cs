using BuildingBlocks.Application.Abstractions;
using Orders.Application.DTOs;

namespace Orders.Application.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Guid Id) : IQuery<OrderDto>;
