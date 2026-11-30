using OrderManagement.Shared.Messaging;
using Order.Application.DTOs.Order;
namespace Order.Application.Features.Order.Queries.GetAllOrders;

public record GetAllOrdersQuery(int UserId) : IQuery<List<OrderDto>>;