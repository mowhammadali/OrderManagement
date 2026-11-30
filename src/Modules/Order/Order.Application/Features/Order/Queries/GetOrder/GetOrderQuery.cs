using OrderManagement.Shared.Messaging;
using Order.Application.DTOs.Order;

namespace Order.Application.Features.Order.Queries.GetOrder;

public record GetOrderQuery(Guid OrderId , int UserId) : IQuery<OrderDto>;