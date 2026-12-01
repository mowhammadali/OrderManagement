using OrderManagement.Shared.Messaging;
namespace Finance.Application.Features.Payment.Commands.CreatePayment;

public record CreatePaymentCommand(
    Guid OrderId,
    int UserId,
    decimal Amount,
    DateTime PaymentDate
) : ICommand<Guid>;