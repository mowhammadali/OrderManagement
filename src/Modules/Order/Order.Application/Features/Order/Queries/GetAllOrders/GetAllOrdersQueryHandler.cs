using AutoMapper;
using Microsoft.Extensions.Logging;
using Order.Application.Abstractions.Persistence;
using Order.Application.Contracts;
using Order.Application.DTOs.Order;
using OrderManagement.Shared.Result;

namespace Order.Application.Features.Order.Queries.GetAllOrders;

public class GetAllOrdersQueryHandler
    : IQueryHandler<GetAllOrdersQuery, List<OrderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<GetAllOrdersQueryHandler> _logger;

    public GetAllOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllOrdersQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<List<OrderDto>>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Getting orders for user {UserId}",
            request.UserId);

        var orders = await _unitOfWork.Orders.GetAllOrdersAsync(request.UserId);

        var result = _mapper.Map<List<OrderDto>>(orders);

        _logger.LogInformation(
            "Retrieved {OrderCount} orders for user {UserId}",
            result.Count,
            request.UserId);

        return Result<List<OrderDto>>.Success(result);
    }
}