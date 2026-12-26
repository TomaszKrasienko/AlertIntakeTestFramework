namespace AlertTrigger.Workflow;

public static class SampleOrders
{
    public static Order Create(OrderScenario scenario)
    {
        var order = new Order(
            Guid.NewGuid(),
            [new OrderLine("BOOK-001", 2), new OrderLine("MUG-002", 1)],
            "SAVE-10",
            new Address("Main Street 1", "00-001", "Warsaw"),
            "card");

        return scenario switch
        {
            OrderScenario.Success => order,
            OrderScenario.InvalidDiscountCode => order with { DiscountCode = "SAVE-1O" },
            OrderScenario.UnknownProduct => order with { Lines = [new OrderLine("LAMP-999", 1)] },
            OrderScenario.ZeroQuantity => order with { Lines = [new OrderLine("BOOK-001", 0)] },
            OrderScenario.InsufficientStock => order with { Lines = [new OrderLine("MUG-002", 500)] },
            OrderScenario.PaymentTimeout => order with { PaymentMethod = "bank-transfer" },
            OrderScenario.MissingAddress => order with { ShippingAddress = null },
            _ => throw new ArgumentOutOfRangeException(nameof(scenario), scenario, "Unknown order scenario.")
        };
    }
}
