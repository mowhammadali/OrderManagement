namespace OrderManagement.Contracts.Events;

public record PaymentCreatedEvent(
    Guid PaymentId,
    Guid OrderId,
    int UserId,
    decimal Amount,
    DateTime PaymentDate
);