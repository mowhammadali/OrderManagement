using Finance.Application.Abstractions.Persistence;

namespace Finance.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    public IPaymentRepository Payments { get; }
    private readonly FinanceDbContext _context;

    public UnitOfWork(FinanceDbContext context, IPaymentRepository payments)
    {
        _context = context;
        Payments = payments;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}