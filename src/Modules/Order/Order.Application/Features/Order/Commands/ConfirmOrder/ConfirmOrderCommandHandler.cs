using Microsoft.Extensions.Logging;
using Order.Application.Abstractions.Messaging;
using Order.Application.Abstractions.Persistence;
using Order.Domain.Enums;
using OrderManagement.Contracts.Events;
using OrderManagement.Shared.Messaging;
using OrderManagement.Shared.Result;

namespace Order.Application.Features.Order.Commands.ConfirmOrder;

public class ConfirmOrderCommandHandler : ICommandHandler<ConfirmedOrderCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<ConfirmOrderCommandHandler> _logger;

    public ConfirmOrderCommandHandler(IUnitOfWork unitOfWork, ILogger<ConfirmOrderCommandHandler> logger,
        IEventPublisher eventPublisher)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _eventPublisher = eventPublisher;
    }

    public async Task<Result> Handle(
        ConfirmedOrderCommand command,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting order confirmation for OrderId: {OrderId}",
            command.OrderId);

        var order = await _unitOfWork.Orders.GetOrderByIdAsync(
            command.OrderId,
            cancellationToken);

        if (order is null)
        {
            _logger.LogWarning(
                "Order {OrderId} was not found.",
                command.OrderId);

            return Result.Failure(Error.NotFound("Order not found"));
        }

        if (order.UserId != command.UserId)
        {
            _logger.LogWarning(
                "Unauthorized attempt to confirm order {OrderId}.",
                command.OrderId);

            return Result.Failure(
                Error.Forbidden("You don't have permission to confirm this order."));
        }

        if (order.Status != OrderStatus.Pending)
        {
            _logger.LogWarning(
                "Order {OrderId} cannot be confirmed because its status is {Status}.",
                command.OrderId,
                order.Status);

            return Result.Failure(
                Error.BadRequest("This order is not pending."));
        }

        order.Status = OrderStatus.Confirmed;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var orderConfirmedEvent = new OrderConfirmedEvent(
            order.Id,
            order.UserId,
            order.Items.Sum(x => x.Amount),
            DateTime.UtcNow
        );

        await _eventPublisher.PublishAsync(
            orderConfirmedEvent,
            cancellationToken);

        _logger.LogInformation(
            "Order {OrderId} successfully confirmed.",
            command.OrderId);

        return Result.Success();
    }
}