namespace Orders.Domain.Services;

public class PricingService
{
    public decimal CalculateTotal(IEnumerable<(int Quantity, decimal UnitPrice)> items) =>
        items.Sum(i => i.Quantity * i.UnitPrice);

    public decimal ApplyDiscount(decimal total, decimal discountPercentage) =>
        total * (1 - Math.Clamp(discountPercentage, 0, 100) / 100m);
}
