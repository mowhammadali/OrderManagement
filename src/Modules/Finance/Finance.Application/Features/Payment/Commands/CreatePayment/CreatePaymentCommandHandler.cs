using Finance.Application.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using OrderManagement.Shared.Messaging;
using OrderManagement.Shared.Result;

namespace Finance.Application.Features.Payment.Commands.CreatePayment;

public class CreatePaymentCommandHandler
    : ICommandHandler<CreatePaymentCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreatePaymentCommandHandler> _logger;

    public CreatePaymentCommandHandler(
        IUnitOfWork unitOfWork,
        ILogger<CreatePaymentCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<Guid>> Handle(
        CreatePaymentCommand command,
        CancellationToken cancellationToken)
    {
        var existingPayment = await _unitOfWork.Payments
            .GetByOrderIdAsync(command.OrderId, cancellationToken);

        if (existingPayment is not null)
        {
            _logger.LogWarning(
                "Payment already exists for OrderId {OrderId}.",
                command.OrderId);

            return Result<Guid>.Success(existingPayment.Id);
        }

        var payment = new Domain.Entities.Payment
        {
            Id = Guid.NewGuid(),
            OrderId = command.OrderId,
            UserId = command.UserId,
            Amount = command.Amount,
            PaymentDate = command.PaymentDate
        };

        _unitOfWork.Payments.Add(payment);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Payment {PaymentId} created for OrderId {OrderId}.",
            payment.Id,
            payment.OrderId);

        return Result<Guid>.Success(payment.Id);
    }
}