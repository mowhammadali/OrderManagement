using OrderManagement.Shared.Messaging;
using Order.Application.DTOs.OrderItem;

namespace Order.Application.Features.Order.Commands.AddItemToCart;

public record AddItemToCartCommand(AddItemDto AddItemModel , int UserId) : ICommand<Guid>;