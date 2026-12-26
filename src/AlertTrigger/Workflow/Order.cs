namespace AlertTrigger.Workflow;

public record Order(
    Guid Id,
    IReadOnlyList<OrderLine> Lines,
    string? DiscountCode,
    Address? ShippingAddress,
    string PaymentMethod);
