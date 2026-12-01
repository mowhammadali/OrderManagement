using Finance.Domain.Entities;

namespace Finance.Application.Abstractions.Persistence;

public interface IPaymentRepository
{
    Task<Payment?> GetByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<List<Payment>> GetPaymentAsync(int userId, CancellationToken cancellationToken);
    void Add(Payment payment);
}