using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain.Results;
using Modules.Orders.Orders.Domain.Aggregates.Order;
using Modules.Orders.Orders.Domain.Repositories;

namespace Modules.Orders.Orders.Application.Commands.CreateOrder;

public sealed class Handler(
    IOrderRepository repository)
    : ICommandHandler<CreateOrderCommand, Guid>
{
    public async Task<Result<Guid>> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = Order.Create(request.CustomerName, request.ShippingAddress);

        foreach (var item in request.Items)
            order.AddItem(item.ProductName, item.Quantity, item.UnitPrice);

        await repository.AddAsync(order, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(order.Id);
    }
}
