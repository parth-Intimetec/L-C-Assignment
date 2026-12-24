namespace OrderManagement;

public sealed class OrderValidationException : Exception
{
    public OrderValidationException(string message)
        : base(message)
    {
    }
}

public sealed class OrderValidator
{
    public void Validate(OrderRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidateItemsNotEmpty(request.Items);
        ValidateCustomer(request.Customer);
        ValidatePaymentMethod(request.PaymentMethod);
        ValidateItems(request.Items!);
    }

    private static void ValidateItemsNotEmpty(IReadOnlyList<OrderItem>? items)
    {
        if (items is null || items.Count == 0)
        {
            throw new OrderValidationException("Order items cannot be empty.");
        }
    }

    private static void ValidateCustomer(Customer? customer)
    {
        if (customer is null || string.IsNullOrWhiteSpace(customer.Name))
        {
            throw new OrderValidationException("Customer name is required.");
        }

        if (string.IsNullOrWhiteSpace(customer.Email))
        {
            throw new OrderValidationException("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(customer.Address))
        {
            throw new OrderValidationException("Address is required.");
        }
    }

    private static void ValidatePaymentMethod(string? paymentMethod)
    {
        if (!PaymentMethodParser.TryParse(paymentMethod, out _))
        {
            throw new OrderValidationException("Invalid payment method.");
        }
    }

    private static void ValidateItems(IReadOnlyList<OrderItem> items)
    {
        foreach (var item in items)
        {
            ValidateItem(item);
        }
    }

    private static void ValidateItem(OrderItem? item)
    {
        if (item is null || item.Quantity <= 0 || item.Price <= 0)
        {
            throw new OrderValidationException("Invalid product details.");
        }

        if (!item.HasSufficientStock())
        {
            throw new OrderValidationException($"Insufficient stock for {item.ProductName}");
        }
    }
}
