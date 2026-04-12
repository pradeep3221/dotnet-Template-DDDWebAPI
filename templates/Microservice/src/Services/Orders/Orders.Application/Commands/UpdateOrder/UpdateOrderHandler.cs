using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Result;
using Orders.Application.Abstractions;
using Orders.Domain.Aggregates.Order;
using Orders.Domain.Exceptions;

namespace Orders.Application.Commands.UpdateOrder;

public sealed class UpdateOrderHandler(IOrderRepository repository)
    : ICommandHandler<UpdateOrderCommand>
{
    public async Task<Result> Handle(UpdateOrderCommand request, CancellationToken ct)
    {
        var order = await repository.GetByIdAsync(request.OrderId, ct)
            ?? throw new OrderNotFoundException(request.OrderId);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            switch (request.Status.ToLowerInvariant())
            {
                case "confirmed": order.Confirm(); break;
                case "shipped": order.Ship(); break;
                case "cancelled": order.Cancel(); break;
                default:
                    return Result.Failure($"Invalid status transition: '{request.Status}'.");
            }
        }

        repository.Update(order);
        await repository.SaveChangesAsync(ct);

        return Result.Success();
    }
}
