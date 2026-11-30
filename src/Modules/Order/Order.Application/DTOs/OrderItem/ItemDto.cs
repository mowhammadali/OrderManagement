namespace Order.Application.DTOs.OrderItem;

public record ItemDto(Guid Id , string ProductName, decimal Amount);