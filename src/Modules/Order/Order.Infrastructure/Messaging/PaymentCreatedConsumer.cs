using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Order.Application.Features.Order.Commands.SetOrderProcessing;
using OrderManagement.Contracts.Events;

namespace Order.Infrastructure.Messaging;

public class PaymentCreatedConsumer : IConsumer<PaymentCreatedEvent>
{
    private readonly ISender _sender;
    private readonly ILogger<PaymentCreatedConsumer> _logger;

    public PaymentCreatedConsumer(
        ISender sender,
        ILogger<PaymentCreatedConsumer> logger)
    {
        _sender = sender;
        _logger = logger;
    }

    public async Task Consume(
        ConsumeContext<PaymentCreatedEvent> context)
    {
        var message = context.Message;

        _logger.LogInformation(
            "Received PaymentCreatedEvent for OrderId {OrderId}.",
            message.OrderId);

        var command = new SetOrderProcessingCommand(
            message.OrderId,
            message.UserId,
            message.PaymentId);

        var result = await _sender.Send(
            command,
            context.CancellationToken);

        if (result.IsFailure)
        {
            _logger.LogError(
                "Failed to update OrderId {OrderId} after payment creation. Error: {Error}",
                message.OrderId,
                result.Error.Message);

            throw new InvalidOperationException(
                $"Failed to process OrderId {message.OrderId}.");
        }

        _logger.LogInformation(
            "Order {OrderId} successfully moved to Processing.",
            message.OrderId);
    }
}