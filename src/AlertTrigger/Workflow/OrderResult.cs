namespace AlertTrigger.Workflow;

public record OrderResult(Guid OrderId, string? FailedStep, string? ErrorType);
