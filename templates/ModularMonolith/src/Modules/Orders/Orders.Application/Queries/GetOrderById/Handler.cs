using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Results;
using Modules.Orders.Orders.Application.DTOs;
using Modules.Orders.Orders.Domain.Exceptions;
using Modules.Orders.Orders.Domain.Repositories;

namespace Modules.Orders.Orders.Application.Queries.GetOrderById;

public sealed class Handler(
    IOrderRepository repository)
    : IQueryHandler<Query, OrderDto>
{
    public async Task<Result<OrderDto>> Handle(
        Query request,
        CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
            throw new OrderNotFoundException(request.OrderId);

        return Result<OrderDto>.Success(OrderDto.FromOrder(order));
    }
}
