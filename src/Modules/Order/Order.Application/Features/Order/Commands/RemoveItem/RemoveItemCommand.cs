using OrderManagement.Shared.Messaging;

namespace Order.Application.Features.Order.Commands.RemoveItem;

public record RemoveItemCommand(Guid ItemId , int UserId) : ICommand;