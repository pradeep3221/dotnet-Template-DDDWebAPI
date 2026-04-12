using System.ComponentModel.DataAnnotations;

namespace Orders.API.Models;

public sealed record CreateOrderRequest(
    [Required] string CustomerId,
    [Required, MinLength(1)] List<CreateOrderItemRequest> Items);

public sealed record CreateOrderItemRequest(
    [Required] string ProductId,
    [Required, MaxLength(200)] string ProductName,
    [Range(1, int.MaxValue)] int Quantity,
    [Range(0, double.MaxValue)] decimal UnitPrice);

public sealed record UpdateOrderRequest(
    [Required] string Status);

public sealed record PagedResponse<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);
