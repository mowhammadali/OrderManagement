using Order.Application.DTOs.OrderItem;
using Order.Domain.Enums;

namespace Order.Application.DTOs.Order;

public record OrderDto(Guid Id, OrderStatus Status, DateTime CreatedAt, IEnumerable<ItemDto> Items);