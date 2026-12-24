namespace OrderManagement;

public sealed class OrderHistoryStore
{
    public const string DefaultFilePath = "order-history.txt";

    private readonly string _filePath;
    private readonly List<Order> _orders = new();

    public OrderHistoryStore(string filePath = DefaultFilePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));
        }

        _filePath = filePath;
    }

    public void Save(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        _orders.Add(order);
        File.AppendAllText(_filePath, FormatCsvLine(order) + Environment.NewLine);
    }

    public void ShowOrderHistory()
    {
        Console.WriteLine("ORDER HISTORY");

        foreach (var order in _orders)
        {
            Console.WriteLine($"{order.OrderId} - {order.Customer.Name} - {order.Pricing.FinalAmount}");
        }
    }

    private static string FormatCsvLine(Order order) =>
        $"{order.OrderId},{order.Customer.Name},{order.Customer.Email},{order.Pricing.FinalAmount}";
}
