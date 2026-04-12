using BuildingBlocks.Application.Abstractions;

namespace Orders.Application.Commands.UpdateOrder;

public sealed record UpdateOrderCommand(
    Guid OrderId,
    string? Status) : ICommand;
