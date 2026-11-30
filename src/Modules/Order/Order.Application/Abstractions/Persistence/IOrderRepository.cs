namespace Order.Application.Abstractions.Persistence;

using Order.Domain.Entities;

public interface IOrderRepository
{
    Task<Order?> GetOrderById(Guid orderId);
    Task<List<Order>> GetOrders(int userId);
}