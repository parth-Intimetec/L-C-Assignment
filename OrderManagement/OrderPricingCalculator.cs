namespace OrderManagement;

public static class DiscountCodes
{
    public const string Save10 = "SAVE10";
    public const string Save20 = "SAVE20";
    public const string Welcome = "WELCOME";
}

public sealed class OrderPricingCalculator
{
    private const decimal Save10Rate = 0.10m;
    private const decimal Save20Rate = 0.20m;
    private const decimal WelcomeRate = 0.05m;
    private const decimal NoDiscount = 0m;

    private static readonly IReadOnlyDictionary<string, decimal> DefaultDiscountRates =
        new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            [DiscountCodes.Save10] = Save10Rate,
            [DiscountCodes.Save20] = Save20Rate,
            [DiscountCodes.Welcome] = WelcomeRate
        };

    private readonly IReadOnlyDictionary<string, decimal> _discountRates;

    public OrderPricingCalculator()
        : this(DefaultDiscountRates)
    {
    }

    public OrderPricingCalculator(IReadOnlyDictionary<string, decimal> discountRates)
    {
        _discountRates = discountRates ?? throw new ArgumentNullException(nameof(discountRates));
    }

    public OrderPricing Calculate(IReadOnlyList<OrderItem> items, string? discountCode)
    {
        decimal subtotal = CalculateSubtotal(items);
        decimal discount = CalculateDiscount(subtotal, discountCode);
        decimal finalAmount = subtotal - discount;

        return new OrderPricing(subtotal, discount, finalAmount);
    }

    public decimal CalculateDiscount(decimal subtotal, string? discountCode)
    {
        if (string.IsNullOrWhiteSpace(discountCode))
        {
            return NoDiscount;
        }

        return _discountRates.TryGetValue(discountCode, out decimal rate)
            ? subtotal * rate
            : NoDiscount;
    }

    private static decimal CalculateSubtotal(IReadOnlyList<OrderItem> items)
    {
        decimal subtotal = 0m;

        foreach (var item in items)
        {
            subtotal += item.CalculateLineTotal();
        }

        return subtotal;
    }
}
