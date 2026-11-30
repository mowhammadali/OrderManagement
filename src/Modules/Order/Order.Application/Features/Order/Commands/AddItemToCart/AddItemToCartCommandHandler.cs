using Microsoft.Extensions.Logging;
using Order.Application.Abstractions.Persistence;
using OrderManagement.Shared.Messaging;
using Order.Domain.Entities;
using Order.Domain.Enums;
using OrderManagement.Shared.Result;

namespace Order.Application.Features.Order.Commands.AddItemToCart;

public class AddItemToCartCommandHandler : ICommandHandler<AddItemToCartCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AddItemToCartCommandHandler> _logger;

    public AddItemToCartCommandHandler(IUnitOfWork unitOfWork, ILogger<AddItemToCartCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<Guid>> Handle(AddItemToCartCommand command, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders
            .GetPendingOrderByUserIdAsync(command.UserId, cancellationToken);

        if (order is null)
        {
            order = new Domain.Entities.Order
            {
                Id = Guid.NewGuid(),
                UserId = command.UserId,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.Orders.AddOrder(order);
        }

        var item = new OrderItem
        {
            Id = Guid.NewGuid(),
            ProductName = command.AddItemModel.Name,
            Amount = command.AddItemModel.Amount,
            OrderId = order.Id
        };

        _unitOfWork.Orders.AddItem(item);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Item {ItemId} added to order {OrderId}.",
            item.Id,
            order.Id);

        return Result<Guid>.Success(order.Id);
    }
}