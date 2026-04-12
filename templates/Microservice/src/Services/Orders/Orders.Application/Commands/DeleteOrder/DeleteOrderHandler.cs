using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Result;
using Orders.Application.Abstractions;
using Orders.Domain.Exceptions;

namespace Orders.Application.Commands.DeleteOrder;

public sealed class DeleteOrderHandler(IOrderRepository repository)
    : ICommandHandler<DeleteOrderCommand>
{
    public async Task<Result> Handle(DeleteOrderCommand request, CancellationToken ct)
    {
        var order = await repository.GetByIdAsync(request.OrderId, ct)
            ?? throw new OrderNotFoundException(request.OrderId);

        repository.Remove(order);
        await repository.SaveChangesAsync(ct);

        return Result.Success();
    }
}
