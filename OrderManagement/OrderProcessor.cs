namespace OrderManagement;

public sealed class OrderProcessor
{
    private const decimal FailedOrderTotal = 0m;

    private readonly OrderValidator _validator;
    private readonly OrderPricingCalculator _pricingCalculator;
    private readonly OrderReceiptPrinter _receiptPrinter;
    private readonly OrderHistoryStore _historyStore;
    private readonly StockUpdater? _stockUpdater;
    private readonly EmailNotifier? _emailNotifier;

    public OrderProcessor(
        OrderValidator validator,
        OrderPricingCalculator pricingCalculator,
        OrderReceiptPrinter receiptPrinter,
        OrderHistoryStore historyStore,
        StockUpdater? stockUpdater = null,
        EmailNotifier? emailNotifier = null)
    {
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _pricingCalculator = pricingCalculator ?? throw new ArgumentNullException(nameof(pricingCalculator));
        _receiptPrinter = receiptPrinter ?? throw new ArgumentNullException(nameof(receiptPrinter));
        _historyStore = historyStore ?? throw new ArgumentNullException(nameof(historyStore));
        _stockUpdater = stockUpdater;
        _emailNotifier = emailNotifier;
    }

    public decimal ProcessOrder(OrderRequest request)
    {
        _receiptPrinter.PrintProcessingBanner();

        try
        {
            var order = ExecuteOrderPipeline(request);
            return order.Pricing.FinalAmount;
        }
        catch (OrderValidationException ex)
        {
            _receiptPrinter.PrintError(ex.Message);
            return FailedOrderTotal;
        }
    }

    public void ShowOrderHistory() => _historyStore.ShowOrderHistory();

    private Order ExecuteOrderPipeline(OrderRequest request)
    {
        _validator.Validate(request);
        var pricing = _pricingCalculator.Calculate(request.Items!, request.DiscountCode);
        _stockUpdater?.DeductStock(request.Items!);
        var order = CreateOrder(request, pricing);
        _receiptPrinter.PrintReceipt(order);
        _historyStore.Save(order);
        _emailNotifier?.SendConfirmation(order);
        _receiptPrinter.PrintCompletionBanner();
        return order;
    }

    private static Order CreateOrder(OrderRequest request, OrderPricing pricing)
    {
        var paymentMethod = PaymentMethodParser.Parse(request.PaymentMethod);

        return new Order
        {
            OrderId = Guid.NewGuid(),
            Customer = request.Customer!,
            Items = request.Items!,
            PaymentMethod = paymentMethod,
            Pricing = pricing
        };
    }
}
