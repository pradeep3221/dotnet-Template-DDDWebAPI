using BuildingBlocks.Application.Abstractions;

namespace Modules.Orders.Orders.Application.Commands.DeleteOrder;

public sealed record DeleteOrderCommand(Guid OrderId) : ICommand;
