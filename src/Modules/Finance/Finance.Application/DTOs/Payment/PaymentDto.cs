namespace Finance.Application.DTOs.Payment;

public record PaymentDto(Guid Id, Guid OrderId, decimal Amount, DateTime PaymentDate);