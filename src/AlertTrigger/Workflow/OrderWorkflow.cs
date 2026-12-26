using System.Globalization;

namespace AlertTrigger.Workflow;

/// <summary>
/// Processes an order step by step and logs the step that failed together with its exception.
/// Some steps contain deliberate defects, so that the logged errors point at real code.
/// </summary>
public class OrderWorkflow(ILogger<OrderWorkflow> logger)
{
    private static readonly Dictionary<string, decimal> Prices = new()
    {
        ["BOOK-001"] = 49.90m,
        ["MUG-002"] = 24.50m
    };

    private static readonly Dictionary<string, int> Stock = new()
    {
        ["BOOK-001"] = 100,
        ["MUG-002"] = 20
    };

    private static readonly TimeSpan PaymentTimeout = TimeSpan.FromMilliseconds(500);

    public async Task<OrderResult> RunAsync(Order order)
    {
        var step = "Pricing";

        try
        {
            var total = CalculateTotal(order);
            LogCompleted(step, order.Id);

            step = "Inventory";
            ReserveStock(order);
            LogCompleted(step, order.Id);

            step = "Payment";
            await ChargeAsync(order, total);
            LogCompleted(step, order.Id);

            step = "Shipping";
            CreateShippingLabel(order);
            LogCompleted(step, order.Id);

            return new OrderResult(order.Id, null, null);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Order workflow failed at step {WorkflowStep} with {ErrorType}, OrderId {OrderId}",
                step,
                exception.GetType().Name,
                order.Id);

            return new OrderResult(order.Id, step, exception.GetType().Name);
        }
    }

    private void LogCompleted(string step, Guid orderId) =>
        logger.LogInformation("Order workflow step {WorkflowStep} completed, OrderId {OrderId}", step, orderId);

    private static decimal CalculateTotal(Order order)
    {
        var total = order.Lines.Sum(line => Prices[line.Sku] * line.Quantity);
        var averageUnitPrice = total / order.Lines.Sum(line => line.Quantity);

        // Free handling for orders of expensive items.
        var handling = averageUnitPrice > 40m ? 0m : 5m;

        if (order.DiscountCode is { } code)
        {
            var percent = int.Parse(code.Split('-')[1], CultureInfo.InvariantCulture);
            total -= total * percent / 100;
        }

        return total + handling;
    }

    private static void ReserveStock(Order order)
    {
        foreach (var line in order.Lines)
        {
            if (Stock[line.Sku] < line.Quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for {line.Sku}: requested {line.Quantity}, available {Stock[line.Sku]}.");
            }
        }
    }

    private async Task ChargeAsync(Order order, decimal total)
    {
        logger.LogInformation("Charging {Total} by {PaymentMethod}, OrderId {OrderId}", total, order.PaymentMethod, order.Id);

        // Simulated payment gateway: bank transfers never answer in time.
        var delay = order.PaymentMethod == "bank-transfer" ? TimeSpan.FromSeconds(30) : TimeSpan.FromMilliseconds(50);

        using var cancellation = new CancellationTokenSource(PaymentTimeout);

        try
        {
            await Task.Delay(delay, cancellation.Token);
        }
        catch (OperationCanceledException exception)
        {
            throw new TimeoutException(
                $"Payment gateway did not respond within {PaymentTimeout.TotalMilliseconds} ms.",
                exception);
        }
    }

    private void CreateShippingLabel(Order order)
    {
        var address = order.ShippingAddress!;

        logger.LogInformation(
            "Shipping label for {PostalCode} {City}, OrderId {OrderId}",
            address.PostalCode,
            address.City,
            order.Id);
    }
}
