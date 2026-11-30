using Order.Application.Contracts;
using Order.Application.DTOs.OrderItem;

namespace Order.Application.Features.Order.Commands.AddItemToCart;

public record AddItemToCartCommand(AddItemDto AddItemModel , int UserId) : ICommand<Guid>;