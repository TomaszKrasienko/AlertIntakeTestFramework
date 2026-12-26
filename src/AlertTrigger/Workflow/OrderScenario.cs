namespace AlertTrigger.Workflow;

/// <summary>
/// Input data set for the order workflow. Every value except <see cref="Success"/> makes one step fail.
/// </summary>
public enum OrderScenario
{
    Success,
    InvalidDiscountCode,
    UnknownProduct,
    ZeroQuantity,
    InsufficientStock,
    PaymentTimeout,
    MissingAddress
}
