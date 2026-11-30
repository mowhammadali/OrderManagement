namespace Finance.Domain.Entities;

public sealed class Payment
{
    public Guid Id { get; init; }
    public Guid UserId { get; set; }
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
}