using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Result;
using Orders.Application.Abstractions;

namespace Orders.Application.Commands.CreateOrder;

public sealed class CreateOrderHandler(IOrderRepository repository)
    : ICommandHandler<CreateOrderCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var items = request.Items
            .Select(i => (i.ProductId, i.ProductName, i.Quantity, i.UnitPrice))
            .ToList();

        var order = Domain.Aggregates.Order.Order.Create(request.CustomerId, items);

        await repository.AddAsync(order, ct);
        await repository.SaveChangesAsync(ct);

        return Result<Guid>.Success(order.Id);
    }
}
