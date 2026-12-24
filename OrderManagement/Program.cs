namespace OrderManagement;

internal static class Program
{
    private static void Main()
    {
        var processor = CreateOrderProcessor();
        var request = CreateSampleOrderRequest();

        decimal total = processor.ProcessOrder(request);

        Console.WriteLine($"Returned Total: {total}");
        processor.ShowOrderHistory();
        Console.ReadLine();
    }

    private static OrderProcessor CreateOrderProcessor() =>
        new(
            new OrderValidator(),
            new OrderPricingCalculator(),
            new OrderReceiptPrinter(),
            new OrderHistoryStore(),
            new StockUpdater(),
            new EmailNotifier());

    private static OrderRequest CreateSampleOrderRequest() =>
        new()
        {
            Customer = new Customer("Rahul", "rahul@example.com", "Patna, Bihar"),
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Laptop",
                    Price = 50000m,
                    Quantity = 1,
                    AvailableStock = 5
                },
                new()
                {
                    ProductName = "Mouse",
                    Price = 1000m,
                    Quantity = 2,
                    AvailableStock = 10
                }
            },
            PaymentMethod = nameof(PaymentMethod.UPI),
            DiscountCode = DiscountCodes.Save10
        };
}
