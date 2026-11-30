using Finance.Application.Abstractions.Persistence;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly FinanceDbContext _financeDbContext;

    public PaymentRepository(FinanceDbContext dbContext)
    {
        _financeDbContext = dbContext;
    }

    public async Task<List<Payment>> GetPaymentAsync(int userId, CancellationToken cancellationToken)
    {
        var payments = await _financeDbContext.Payments.Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        return payments;
    }

    public Task CreatePaymentAsync(Payment payment, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}