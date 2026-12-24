namespace OrderManagement;

public sealed class EmailNotifier
{
    public void SendConfirmation(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        Console.WriteLine($"Sending confirmation email to {order.Customer.Email}");
        Console.WriteLine("Email sent successfully.");
    }
}
