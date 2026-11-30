namespace Order.Domain.Entities;

public sealed class OrderItem
{
    public Guid Id { get; init; }
    public string ItemName { get; set; } = null!;
    public decimal Price { get; set; }
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
}