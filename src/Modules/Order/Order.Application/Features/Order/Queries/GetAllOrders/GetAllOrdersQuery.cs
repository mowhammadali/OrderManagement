using Order.Application.Contracts;
using OrderEntitiy = Order.Domain.Entities.Order;
namespace Order.Application.Features.Order.Queries.GetAllOrders;

public record GetAllOrdersQuery(int UserId) : IQuery<List<OrderEntitiy>>;