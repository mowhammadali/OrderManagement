namespace Order.Application.Abstractions.Persistence;

using Order.Domain.Entities;

public interface IOrderRepository
{
    Task<Order?> GetOrderByIdAsync(Guid orderId);
    Task<List<Order>> GetAllOrdersAsync(int userId);
}