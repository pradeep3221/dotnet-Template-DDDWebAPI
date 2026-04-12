using System.ComponentModel.DataAnnotations;

namespace Modules.Orders.Orders.API.Models;

public class CreateOrderRequest
{
    [Required, MaxLength(200)]
    public string CustomerName { get; init; } = string.Empty;

    [Required, MaxLength(500)]
    public string ShippingAddress { get; init; } = string.Empty;

    [Required, MinLength(1)]
    public List<CreateOrderItemRequest> Items { get; init; } = [];
}

public class CreateOrderItemRequest
{
    [Required, MaxLength(200)]
    public string ProductName { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }

    [Range(0.01, double.MaxValue)]
    public decimal UnitPrice { get; init; }
}

public class UpdateOrderRequest
{
    [Required, MaxLength(200)]
    public string CustomerName { get; init; } = string.Empty;

    [Required, MaxLength(500)]
    public string ShippingAddress { get; init; } = string.Empty;
}

public class PagedResponse<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}
