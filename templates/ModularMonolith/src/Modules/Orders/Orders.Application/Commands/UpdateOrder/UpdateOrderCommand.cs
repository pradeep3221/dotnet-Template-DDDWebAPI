using BuildingBlocks.Application.Abstractions;

namespace Modules.Orders.Orders.Application.Commands.UpdateOrder;

public sealed record UpdateOrderCommand(
    Guid OrderId,
    string CustomerName,
    string ShippingAddress) : ICommand;
