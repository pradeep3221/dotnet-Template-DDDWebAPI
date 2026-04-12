using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Result;
using Orders.Application.Abstractions;
using Orders.Application.DTOs;
using Orders.Domain.Exceptions;

namespace Orders.Application.Queries.GetOrderById;

public sealed class GetOrderByIdHandler(IOrderRepository repository)
    : IQueryHandler<GetOrderByIdQuery, OrderDto>
{
    public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await repository.GetByIdAsync(request.Id, ct)
            ?? throw new OrderNotFoundException(request.Id);

        return Result<OrderDto>.Success(OrderDto.FromOrder(order));
    }
}
