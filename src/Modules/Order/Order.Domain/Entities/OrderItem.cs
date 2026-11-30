namespace Order.Domain.Entities;

public sealed class OrderItem
{
    public Guid Id { get; init; }
    public string ProductName { get; set; } = null!;
    public decimal Amount { get; set; }
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
}