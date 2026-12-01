namespace Finance.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    public IPaymentRepository Payments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}