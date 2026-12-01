using Finance.Application.Features.Payment.Commands.CreatePayment;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Contracts.Events;

namespace Finance.Infrastructure.Messaging;

public class OrderConfirmedConsumer : IConsumer<OrderConfirmedEvent>
{
    private readonly ISender _sender;
    private readonly ILogger<OrderConfirmedConsumer> _logger;

    public OrderConfirmedConsumer(
        ISender sender,
        ILogger<OrderConfirmedConsumer> logger)
    {
        _sender = sender;
        _logger = logger;
    }

    public async Task Consume(
        ConsumeContext<OrderConfirmedEvent> context)
    {
        var message = context.Message;

        _logger.LogInformation(
            "Received OrderConfirmedEvent for OrderId {OrderId}.",
            message.OrderId);

        var command = new CreatePaymentCommand(
            message.OrderId,
            message.UserId,
            message.Amount,
            message.ConfirmedAt
        );

        var result = await _sender.Send(
            command,
            context.CancellationToken);

        if (result.IsFailure)
        {
            _logger.LogError(
                "Payment creation failed for OrderId {OrderId}. Error: {Error}",
                message.OrderId,
                result.Error.Message);

            throw new InvalidOperationException(
                $"Payment creation failed for OrderId {message.OrderId}.");
        }

        _logger.LogInformation(
            "Payment created successfully for OrderId {OrderId}. PaymentId: {PaymentId}",
            message.OrderId,
            result.Value);
    }
}