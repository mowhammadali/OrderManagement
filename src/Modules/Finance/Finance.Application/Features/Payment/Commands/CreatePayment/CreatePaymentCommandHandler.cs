using Finance.Application.Abstractions.Messaging;
using Finance.Application.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using OrderManagement.Contracts.Events;
using OrderManagement.Shared.Messaging;
using OrderManagement.Shared.Result;

namespace Finance.Application.Features.Payment.Commands.CreatePayment;

public class CreatePaymentCommandHandler
    : ICommandHandler<CreatePaymentCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<CreatePaymentCommandHandler> _logger;

    public CreatePaymentCommandHandler(
        IUnitOfWork unitOfWork,
        ILogger<CreatePaymentCommandHandler> logger, IEventPublisher eventPublisher)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _eventPublisher = eventPublisher;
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

        var paymentCreatedEvent = new PaymentCreatedEvent(
            payment.Id,
            payment.OrderId,
            payment.UserId,
            payment.Amount,
            payment.PaymentDate
        );

        await _eventPublisher.PublishAsync(
            paymentCreatedEvent,
            cancellationToken);

        _logger.LogInformation(
            "Payment {PaymentId} created for OrderId {OrderId}.",
            payment.Id,
            payment.OrderId);

        return Result<Guid>.Success(payment.Id);
    }
}