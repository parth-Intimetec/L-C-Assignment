namespace OrderManagement;

public enum PaymentMethod
{
    Cash,
    Card,
    UPI
}

public static class PaymentMethodParser
{
    private static readonly IReadOnlyDictionary<string, PaymentMethod> SupportedMethods =
        new Dictionary<string, PaymentMethod>(StringComparer.Ordinal)
        {
            [nameof(PaymentMethod.Cash)] = PaymentMethod.Cash,
            [nameof(PaymentMethod.Card)] = PaymentMethod.Card,
            [nameof(PaymentMethod.UPI)] = PaymentMethod.UPI
        };

    public static bool TryParse(string? value, out PaymentMethod paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            paymentMethod = default;
            return false;
        }

        return SupportedMethods.TryGetValue(value, out paymentMethod);
    }

    public static PaymentMethod Parse(string? value)
    {
        if (!TryParse(value, out var paymentMethod))
        {
            throw new ArgumentException("Invalid payment method.", nameof(value));
        }

        return paymentMethod;
    }
}

public sealed record Customer(string? Name, string? Email, string? Address);

public sealed class OrderItem
{
    private int _availableStock;

    public required string ProductName { get; init; }
    public decimal Price { get; init; }
    public int Quantity { get; init; }

    public int AvailableStock
    {
        get => _availableStock;
        init => _availableStock = value;
    }

    public decimal CalculateLineTotal() => Price * Quantity;

    public bool HasSufficientStock() => Quantity <= _availableStock;

    public void DeductStock()
    {
        if (!HasSufficientStock())
        {
            throw new InvalidOperationException($"Insufficient stock for {ProductName}");
        }

        _availableStock -= Quantity;
    }
}

public sealed class OrderRequest
{
    public Customer? Customer { get; init; }
    public IReadOnlyList<OrderItem>? Items { get; init; }
    public string? PaymentMethod { get; init; }
    public string? DiscountCode { get; init; }
}

public sealed record OrderPricing(decimal Subtotal, decimal Discount, decimal FinalAmount);

public sealed class Order
{
    public required Guid OrderId { get; init; }
    public required Customer Customer { get; init; }
    public required IReadOnlyList<OrderItem> Items { get; init; }
    public required PaymentMethod PaymentMethod { get; init; }
    public required OrderPricing Pricing { get; init; }
}
