using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Result;
using Orders.Application.Abstractions;
using Orders.Application.Common;
using Orders.Application.DTOs;

namespace Orders.Application.Queries.GetOrders;

public sealed class GetOrdersHandler(IOrderRepository repository)
    : IQueryHandler<GetOrdersQuery, PagedResult<OrderDto>>
{
    public async Task<Result<PagedResult<OrderDto>>> Handle(GetOrdersQuery request, CancellationToken ct)
    {
        var (items, totalCount) = await repository.GetPagedAsync(
            request.Page, request.PageSize, request.Status, ct);

        var dtos = items.Select(OrderDto.FromOrder).ToList();

        return Result<PagedResult<OrderDto>>.Success(
            new PagedResult<OrderDto>(dtos, totalCount, request.Page, request.PageSize));
    }
}
