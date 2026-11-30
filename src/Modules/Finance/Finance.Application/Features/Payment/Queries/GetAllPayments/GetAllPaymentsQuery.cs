using Finance.Application.DTOs.Payment;
using OrderManagement.Shared.Messaging;

namespace Finance.Application.Features.Payment.Queries.GetAllPayments;

public record GetAllPaymentsQuery(int UserId) : IQuery<List<PaymentDto>>;