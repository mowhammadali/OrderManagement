using Order.Application.Contracts;
using Order.Application.DTOs.Order;

namespace Order.Application.Features.Order.Queries.GetOrder;

public record GetOrderQuery(Guid OrderId , int UserId) : IQuery<OrderDto>;