namespace OrderManagement;

public sealed class OrderReceiptPrinter
{
    private const string BannerDivider = "================================";
    private const string SectionDivider = "--------------------------------";

    public void PrintProcessingBanner()
    {
        Console.WriteLine(BannerDivider);
        Console.WriteLine("       ORDER PROCESSING");
        Console.WriteLine(BannerDivider);
    }

    public void PrintError(string message) => Console.WriteLine(message);

    public void PrintReceipt(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        PrintPaymentSelection(order.PaymentMethod);
        PrintCustomerSummary(order);
        PrintLineItems(order.Items);
        PrintTotals(order);
    }

    public void PrintCompletionBanner()
    {
        Console.WriteLine("Order processed successfully.");
        Console.WriteLine(BannerDivider);
    }

    private static void PrintPaymentSelection(PaymentMethod paymentMethod) =>
        Console.WriteLine($"{paymentMethod} payment selected.");

    private static void PrintCustomerSummary(Order order)
    {
        Console.WriteLine(SectionDivider);
        Console.WriteLine($"Customer: {order.Customer.Name}");
        Console.WriteLine($"Email: {order.Customer.Email}");
        Console.WriteLine($"Address: {order.Customer.Address}");
        Console.WriteLine($"Payment: {order.PaymentMethod}");
        Console.WriteLine(SectionDivider);
    }

    private static void PrintLineItems(IReadOnlyList<OrderItem> items)
    {
        foreach (var item in items)
        {
            Console.WriteLine($"{item.ProductName} | {item.Quantity} | {item.Price} | {item.CalculateLineTotal()}");
        }
    }

    private static void PrintTotals(Order order)
    {
        Console.WriteLine(SectionDivider);
        Console.WriteLine($"Subtotal: {order.Pricing.Subtotal}");
        Console.WriteLine($"Discount: {order.Pricing.Discount}");
        Console.WriteLine($"Final Amount: {order.Pricing.FinalAmount}");
        Console.WriteLine($"Order ID: {order.OrderId}");
    }
}
