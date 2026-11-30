using Microsoft.Extensions.Logging;
using Order.Application.Abstractions.Persistence;
using Order.Application.Contracts;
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
        OrderItem item = new OrderItem()
        {
            Id = Guid.NewGuid(),
            ProductName = command.AddItemModel.Name,
            Amount = command.AddItemModel.Amount,
        };

        var pendingOrder = await _unitOfWork.Orders.GetPendingOrderByUserIdAsync(command.UserId);

        if (pendingOrder is not null)
        {
            pendingOrder.Items.Add(item);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Item {ProductName} added to order {OrderId} for user {UserId}",
                item.ProductName,
                pendingOrder.Id,
                command.UserId);

            return Result<Guid>.Success(pendingOrder.Id);
        }

        Domain.Entities.Order newOrder = new Domain.Entities.Order()
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null,
            Items = new List<OrderItem>() { item }
        };

        _unitOfWork.Orders.AddOrder(newOrder);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Item {ProductName} added to order {OrderId} for user {UserId}",
            item.ProductName,
            newOrder.Id,
            command.UserId);

        return Result<Guid>.Success(newOrder.Id);
    }
}