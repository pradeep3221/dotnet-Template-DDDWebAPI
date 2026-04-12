using BuildingBlocks.Application.Abstractions;

namespace Orders.Application.Commands.CreateOrder;

public sealed record CreateOrderCommand(
    string CustomerId,
    List<CreateOrderItemDto> Items) : ICommand<Guid>;

public sealed record CreateOrderItemDto(
    string ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);
