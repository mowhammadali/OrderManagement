using Microsoft.Extensions.Logging;
using Order.Application.Abstractions.Persistence;
using Order.Domain.Enums;
using OrderManagement.Shared.Messaging;
using OrderManagement.Shared.Result;

namespace Order.Application.Features.Order.Commands.SetOrderProcessing;

public class SetOrderProcessingCommandHandler
    : ICommandHandler<SetOrderProcessingCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SetOrderProcessingCommandHandler> _logger;

    public SetOrderProcessingCommandHandler(
        IUnitOfWork unitOfWork,
        ILogger<SetOrderProcessingCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result> Handle(
        SetOrderProcessingCommand command,
        CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetOrderByIdAsync(
            command.OrderId,
            cancellationToken);

        if (order is null)
        {
            _logger.LogWarning(
                "Order {OrderId} was not found while processing payment {PaymentId}.",
                command.OrderId,
                command.PaymentId);

            return Result.Failure(Error.NotFound("Order not found."));
        }

        if (order.UserId != command.UserId)
        {
            _logger.LogError(
                "Payment ownership mismatch for OrderId {OrderId}.",
                command.OrderId);

            return Result.Failure(
                Error.Forbidden("Payment does not belong to this order."));
        }

        if (order.Status == OrderStatus.Processing)
            return Result.Success();

        if (order.Status != OrderStatus.Confirmed)
        {
            return Result.Failure(
                Error.BadRequest("Order is not in Confirmed status."));
        }

        order.Status = OrderStatus.Processing;
        order.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Order {OrderId} status changed to Processing after payment {PaymentId}.",
            order.Id,
            command.PaymentId);

        return Result.Success();
    }
}