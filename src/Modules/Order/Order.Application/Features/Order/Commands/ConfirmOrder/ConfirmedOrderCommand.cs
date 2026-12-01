using OrderManagement.Shared.Messaging;

namespace Order.Application.Features.Order.Commands.ConfirmOrder;

public record ConfirmedOrderCommand(int UserId , Guid OrderId) : ICommand;