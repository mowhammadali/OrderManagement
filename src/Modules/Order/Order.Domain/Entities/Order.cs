using Order.Domain.Enums;

namespace Order.Domain.Entities;

public sealed class Order
{
    public Guid Id { get; init; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}