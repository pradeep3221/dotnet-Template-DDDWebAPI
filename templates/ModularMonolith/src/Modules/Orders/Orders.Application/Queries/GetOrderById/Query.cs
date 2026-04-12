using BuildingBlocks.Application.Abstractions;
using Modules.Orders.Orders.Application.DTOs;

namespace Modules.Orders.Orders.Application.Queries.GetOrderById;

public sealed record Query(Guid OrderId) : IQuery<OrderDto>;
