using AutoMapper;
using Microsoft.Extensions.Logging;
using Order.Application.Abstractions.Caching;
using Order.Application.Abstractions.Persistence;
using Order.Application.Common;
using OrderManagement.Shared.Messaging;
using Order.Application.DTOs.Order;
using OrderManagement.Shared.Result;

namespace Order.Application.Features.Order.Queries.GetAllOrders;

public class GetAllOrdersQueryHandler
    : IQueryHandler<GetAllOrdersQuery, List<OrderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;
    private readonly ILogger<GetAllOrdersQueryHandler> _logger;

    public GetAllOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllOrdersQueryHandler> logger,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
        _cacheService = cacheService;
    }

    public async Task<Result<List<OrderDto>>> Handle(GetAllOrdersQuery command, CancellationToken cancellationToken)
    {
        var cacheKey = OrderCacheKeys.UserOrders(command.UserId);

        try
        {
            var cachedOrders = await _cacheService
                .GetAsync<List<OrderDto>>(cacheKey, cancellationToken);

            if (cachedOrders is not null)
            {
                _logger.LogInformation(
                    "Orders retrieved from cache.");

                return Result<List<OrderDto>>.Success(cachedOrders);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Unable to retrieve orders from cache. Falling back to database.");
        }

        _logger.LogInformation(
            "Getting orders for user {UserId}",
            command.UserId);

        var orders = await _unitOfWork.Orders.GetAllOrdersAsync(command.UserId, cancellationToken);

        var result = _mapper.Map<List<OrderDto>>(orders);

        _logger.LogInformation(
            "Retrieved {OrderCount} orders for user {UserId}",
            result.Count,
            command.UserId);

        try
        {
            await _cacheService.SetAsync(
                cacheKey,
                result,
                TimeSpan.FromMinutes(1),
                cancellationToken);

            _logger.LogInformation(
                "Orders successfully stored in cache.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Unable to store orders in cache.");
        }

        return Result<List<OrderDto>>.Success(result);
    }
}