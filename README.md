# AlertIntakeTestsFramework

Blazor app with an order processing workflow that fails in different ways. Logs go to Seq through Serilog.

## Run

```bash
docker compose up -d
./seq/setup-alert.sh        # requires jq
dotnet run --project src/AlertTrigger --launch-profile http
```

- App: http://localhost:5141 (one button per scenario)
- Command line: `curl -X POST "http://localhost:5141/api/orders?scenario=ZeroQuantity"`
- Seq: http://localhost:5341 (alerts: http://localhost:5341/#/alerts)

Workflow steps: Pricing → Inventory → Payment → Shipping. The first failing step stops the order.

| Scenario | Failing step | Exception | Cause |
|---|---|---|---|
| `Success` (default) | - | - | - |
| `InvalidDiscountCode` | Pricing | `FormatException` | code is not validated before parsing |
| `UnknownProduct` | Pricing | `KeyNotFoundException` | SKU is not checked against the price list |
| `ZeroQuantity` | Pricing | `DivideByZeroException` | zero quantity is not rejected |
| `InsufficientStock` | Inventory | `InvalidOperationException` | business rule, not a code defect |
| `PaymentTimeout` | Payment | `TimeoutException` | external dependency, not a code defect |
| `MissingAddress` | Shipping | `NullReferenceException` | missing address is not checked |

Every failure is one `Error` event with the exception and the properties `WorkflowStep`, `ErrorType`, `OrderId`,
`service` (`order-service`) and `environment`. The Seq alert `Order workflow failed` checks one-minute windows,
so it fires up to about two minutes after the failure.

Seq runs without authentication and is bound to localhost only. For local development only.
