using Microsoft.Extensions.Logging;
using Order.Application.Abstractions.Persistence;
using OrderManagement.Shared.Messaging;
using Order.Domain.Enums;
using OrderManagement.Shared.Result;

namespace Order.Application.Features.Order.Commands.RemoveItem;

public class RemoveItemCommandHandler : ICommandHandler<RemoveItemCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RemoveItemCommandHandler> _logger;

    public RemoveItemCommandHandler(IUnitOfWork unitOfWork, ILogger<RemoveItemCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result> Handle(
        RemoveItemCommand command,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Removing item {ItemId} from cart.",
            command.ItemId);

        var item = await _unitOfWork.Orders
            .GetOrderItemByIdAsync(command.ItemId, cancellationToken);

        if (item is null)
        {
            _logger.LogWarning(
                "Item {ItemId} was not found.",
                command.ItemId);

            return Result.Failure(Error.NotFound("Item not found"));
        }

        if (item.Order.UserId != command.UserId)
        {
            _logger.LogWarning(
                "Unauthorized attempt to remove item {ItemId} from order {OrderId}.",
                item.Id,
                item.OrderId);

            return Result.Failure(
                Error.Forbidden("You don't have permission to remove this item."));
        }

        if (item.Order.Status != OrderStatus.Pending)
        {
            _logger.LogWarning(
                "Item {ItemId} cannot be removed because order {OrderId} is not pending.",
                item.Id,
                item.OrderId);

            return Result.Failure(
                Error.BadRequest("Items can only be removed from pending orders."));
        }

        _unitOfWork.Orders.RemoveOrderItem(item);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Item {ItemId} successfully removed from order {OrderId}.",
            item.Id,
            item.OrderId);

        return Result.Success();
    }
}