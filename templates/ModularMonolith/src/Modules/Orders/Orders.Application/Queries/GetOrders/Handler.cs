using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Results;
using Modules.Orders.Orders.Application.DTOs;
using Modules.Orders.Orders.Domain.Repositories;

namespace Modules.Orders.Orders.Application.Queries.GetOrders;

public sealed class Handler(
    IOrderRepository repository)
    : IQueryHandler<Query, PagedResult<OrderDto>>
{
    public async Task<Result<PagedResult<OrderDto>>> Handle(
        Query request,
        CancellationToken cancellationToken)
    {
        var allOrders = await repository.GetAllAsync(cancellationToken);

        var filtered = string.IsNullOrEmpty(request.Status)
            ? allOrders
            : allOrders.Where(o => o.Status.ToString().Equals(
                request.Status, StringComparison.OrdinalIgnoreCase)).ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(OrderDto.FromOrder)
            .ToList();

        return Result<PagedResult<OrderDto>>.Success(
            new PagedResult<OrderDto>(items, totalCount, request.Page, request.PageSize));
    }
}
