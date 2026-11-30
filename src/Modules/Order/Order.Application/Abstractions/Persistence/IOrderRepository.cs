namespace Order.Application.Abstractions.Persistence;

using Order.Domain.Entities;

public interface IOrderRepository
{
    Task<Order?> GetOrderByIdAsync(Guid orderId, CancellationToken cancellationToken);
    Task<Order?> GetPendingOrderByUserIdAsync(int userId, CancellationToken cancellationToken);
    Task<OrderItem?> GetOrderItemByIdAsync(Guid orderId, CancellationToken cancellationToken);
    Task<List<Order>> GetAllOrdersAsync(int userId, CancellationToken cancellationToken);
    void AddOrder(Order order);
    void AddItem(OrderItem orderItem);
    void RemoveOrderItem(OrderItem orderItem);
}