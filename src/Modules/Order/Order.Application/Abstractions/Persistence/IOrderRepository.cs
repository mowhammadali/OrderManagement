namespace Order.Application.Abstractions.Persistence;

using Order.Domain.Entities;

public interface IOrderRepository
{
    Task<Order?> GetOrderByIdAsync(Guid orderId);
    Task<Order?> GetPendingOrderByUserIdAsync(int userId);
    Task<List<Order>> GetAllOrdersAsync(int userId);
    void AddOrder(Order order);
}