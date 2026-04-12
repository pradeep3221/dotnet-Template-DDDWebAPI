using BuildingBlocks.Application.Abstractions;

namespace Modules.Orders.Orders.Application.Commands.CreateOrder;

public sealed record CreateOrderCommand(
    string CustomerName,
    string ShippingAddress,
    List<CreateOrderItemCommand> Items) : ICommand<Guid>;

public sealed record CreateOrderItemCommand(
    string ProductName,
    int Quantity,
    decimal UnitPrice);
