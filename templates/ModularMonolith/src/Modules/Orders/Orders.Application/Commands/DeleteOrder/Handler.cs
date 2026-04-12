using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Results;
using Modules.Orders.Orders.Domain.Exceptions;
using Modules.Orders.Orders.Domain.Repositories;

namespace Modules.Orders.Orders.Application.Commands.DeleteOrder;

public sealed class Handler(
    IOrderRepository repository)
    : ICommandHandler<DeleteOrderCommand>
{
    public async Task<Result> Handle(
        DeleteOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
            throw new OrderNotFoundException(request.OrderId);

        repository.Remove(order);
        await repository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
