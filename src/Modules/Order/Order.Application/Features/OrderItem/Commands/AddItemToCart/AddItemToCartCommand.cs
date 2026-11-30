using Order.Application.Contracts;
using Order.Application.DTOs.OrderItem;

namespace Order.Application.Features.OrderItem.Commands.AddItemToCart;

public record AddItemToCartCommand(AddItemDto Request) : ICommand<Guid>;