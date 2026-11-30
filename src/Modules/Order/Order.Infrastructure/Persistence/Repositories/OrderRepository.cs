using Microsoft.EntityFrameworkCore;
using Order.Application.Abstractions.Persistence;

namespace Order.Infrastructure.Persistence.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _orderDbContext;

    public OrderRepository(OrderDbContext orderDbContext)
    {
        _orderDbContext = orderDbContext;
    }

    public Task<Domain.Entities.Order?> GetOrderByIdAsync(Guid orderId)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Domain.Entities.Order>> GetAllOrdersAsync(int userId)
    {
        var orders = await _orderDbContext.Orders.Where(x => x.UserId == userId).ToListAsync();

        return orders;
    }
}