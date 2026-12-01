using OrderManagement.Shared.Messaging;
namespace Order.Application.Features.Order.Commands.SetOrderProcessing;

public record SetOrderProcessingCommand(
    Guid OrderId,
    int UserId,
    Guid PaymentId
) : ICommand;