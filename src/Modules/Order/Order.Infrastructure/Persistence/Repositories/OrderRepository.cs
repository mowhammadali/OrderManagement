using Microsoft.EntityFrameworkCore;
using Order.Application.Abstractions.Persistence;
using Order.Domain.Enums;

namespace Order.Infrastructure.Persistence.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _orderDbContext;

    public OrderRepository(OrderDbContext orderDbContext)
    {
        _orderDbContext = orderDbContext;
    }

    public async Task<Domain.Entities.Order?> GetOrderByIdAsync(Guid orderId)
    {
        var order = await _orderDbContext.Orders.Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == orderId);

        return order;
    }

    public async Task<Domain.Entities.Order?> GetPendingOrderByUserIdAsync(int userId)
    {
        var order = await _orderDbContext.Orders.Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.UserId == userId && x.Status == OrderStatus.Pending);

        return order;
    }

    public async Task<List<Domain.Entities.Order>> GetAllOrdersAsync(int userId)
    {
        var orders = await _orderDbContext.Orders.Include(x => x.Items)
            .Where(x => x.UserId == userId).ToListAsync();

        return orders;
    }

    public void AddOrder(Domain.Entities.Order order)
    {
        _orderDbContext.Orders.Add(order);
    }
}