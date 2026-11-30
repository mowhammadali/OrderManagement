using Finance.Domain.Entities;

namespace Finance.Application.Abstractions.Persistence;

public interface IPaymentRepository
{
    Task<List<Payment>> GetPaymentAsync(int userId, CancellationToken cancellationToken);
    Task CreatePaymentAsync(Payment payment, CancellationToken cancellationToken);
}