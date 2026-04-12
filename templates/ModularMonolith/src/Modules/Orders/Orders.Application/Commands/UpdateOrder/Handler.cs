using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Results;
using Modules.Orders.Orders.Domain.Exceptions;
using Modules.Orders.Orders.Domain.Repositories;

namespace Modules.Orders.Orders.Application.Commands.UpdateOrder;

public sealed class Handler(
    IOrderRepository repository)
    : ICommandHandler<UpdateOrderCommand>
{
    public async Task<Result> Handle(
        UpdateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
            throw new OrderNotFoundException(request.OrderId);

        order.Update(request.CustomerName, request.ShippingAddress);
        repository.Update(order);
        await repository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
