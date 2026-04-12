using BuildingBlocks.Application.Abstractions;

namespace Orders.Application.Commands.DeleteOrder;

public sealed record DeleteOrderCommand(Guid OrderId) : ICommand;
