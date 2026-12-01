namespace OrderManagement.Contracts.Events;

public record OrderConfirmedEvent(
    Guid OrderId,
    int UserId,
    decimal Amount,
    DateTime ConfirmedAt
);