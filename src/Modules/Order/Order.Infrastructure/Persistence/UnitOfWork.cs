using Order.Application.Abstractions.Persistence;

namespace Order.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    public IOrderRepository Orders { get; }

    private readonly OrderDbContext _context;

    public UnitOfWork(
        IOrderRepository orderRepository,
        OrderDbContext orderDbContext)
    {
        Orders = orderRepository;
        _context = orderDbContext;
    }

    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}