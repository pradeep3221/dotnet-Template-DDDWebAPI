using BuildingBlocks.Application.Abstractions;
using Orders.Application.Common;
using Orders.Application.DTOs;

namespace Orders.Application.Queries.GetOrders;

public sealed record GetOrdersQuery(
    int Page = 1,
    int PageSize = 10,
    string? Status = null) : IQuery<PagedResult<OrderDto>>;
