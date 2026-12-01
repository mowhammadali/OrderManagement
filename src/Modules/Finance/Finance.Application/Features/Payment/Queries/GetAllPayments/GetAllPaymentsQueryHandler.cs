using AutoMapper;
using Finance.Application.Abstractions.Persistence;
using Finance.Application.DTOs.Payment;
using Microsoft.Extensions.Logging;
using OrderManagement.Shared.Messaging;
using OrderManagement.Shared.Result;

namespace Finance.Application.Features.Payment.Queries.GetAllPayments;

public sealed class GetAllPaymentsQueryHandler : IQueryHandler<GetAllPaymentsQuery, List<PaymentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<GetAllPaymentsQueryHandler> _logger;

    public GetAllPaymentsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllPaymentsQueryHandler> logger,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<Result<List<PaymentDto>>> Handle(GetAllPaymentsQuery command, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Getting payments for user {UserId}",
            command.UserId);


        var payments = await _unitOfWork.Payments.GetPaymentAsync(command.UserId, cancellationToken);
        var result = _mapper.Map<List<PaymentDto>>(payments);

        _logger.LogInformation(
            "Retrieved {PaymentsCount} payments for user {UserId}",
            result.Count,
            command.UserId);

        return Result<List<PaymentDto>>.Success(result);
    }
}