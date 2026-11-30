using Order.Domain.Enums;

namespace Order.Domain.Entities;

public sealed class Order
{
    public Guid Id { get; init; }
    public int CustomerId { get; init; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}