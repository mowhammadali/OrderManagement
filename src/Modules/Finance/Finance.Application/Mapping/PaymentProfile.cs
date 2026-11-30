using AutoMapper;
using Finance.Application.DTOs.Payment;
using Finance.Domain.Entities;

namespace Finance.Application.Mapping;

public class PaymentProfile : Profile
{
    public PaymentProfile()
    {
        CreateMap<Payment, PaymentDto>();
    }
}