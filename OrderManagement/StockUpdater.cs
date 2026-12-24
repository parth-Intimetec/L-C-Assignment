namespace OrderManagement;

public sealed class StockUpdater
{
    public void DeductStock(IReadOnlyList<OrderItem> items)
    {
        foreach (var item in items)
        {
            item.DeductStock();
        }
    }
}
