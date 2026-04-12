using BuildingBlocks.Application.Abstractions;
using Modules.Orders.Orders.Application.DTOs;

namespace Modules.Orders.Orders.Application.Queries.GetOrders;

public sealed record Query(
    int Page = 1,
    int PageSize = 10,
    string? Status = null) : IQuery<PagedResult<OrderDto>>;
