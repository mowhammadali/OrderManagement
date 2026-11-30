using AutoMapper;
using Order.Application.DTOs.Order;
using Order.Application.DTOs.OrderItem;
using Order.Domain.Entities;

namespace Order.Application.Mapping;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Domain.Entities.Order, OrderDto>();

        CreateMap<OrderItem, ItemDto>();
    }
}