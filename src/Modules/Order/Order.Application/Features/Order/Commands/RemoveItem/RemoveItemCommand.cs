using Order.Application.Contracts;

namespace Order.Application.Features.Order.Commands.RemoveItem;

public record RemoveItemCommand(Guid ItemId , int UserId) : ICommand;