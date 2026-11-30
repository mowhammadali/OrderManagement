namespace Order.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    public IOrderRepository Orders { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}