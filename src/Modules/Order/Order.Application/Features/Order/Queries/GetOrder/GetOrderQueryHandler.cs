using AutoMapper;
using Microsoft.Extensions.Logging;
using Order.Application.Abstractions.Persistence;
using OrderManagement.Shared.Messaging;
using Order.Application.DTOs.Order;
using OrderManagement.Shared.Result;

namespace Order.Application.Features.Order.Queries.GetOrder;

public class GetOrderQueryHandler : IQueryHandler<GetOrderQuery, OrderDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<GetOrderQueryHandler> _logger;

    public GetOrderQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetOrderQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<OrderDto>> Handle(GetOrderQuery command, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Retrieving order {OrderId} for user {UserId}",
            command.OrderId,
            command.UserId);

        var order = await _unitOfWork.Orders.GetOrderByIdAsync(command.OrderId , cancellationToken);

        if (order is null)
        {
            _logger.LogWarning(
                "Order {OrderId} was not found for user {UserId}",
                command.OrderId,
                command.UserId);

            return Result<OrderDto>.Failure(Error.NotFound("Order not found"));
        }

        if (order.UserId != command.UserId)
        {
            _logger.LogWarning(
                "User {UserId} attempted to access order {OrderId} owned by user {OwnerId}",
                command.UserId,
                command.OrderId,
                order.UserId);

            return Result<OrderDto>.Failure(Error.Forbidden("You don't have permission to view this order"));
        }

        _logger.LogInformation(
            "Order {OrderId} successfully retrieved for user {UserId}",
            command.OrderId,
            command.UserId);

        var response = _mapper.Map<OrderDto>(order);

        return Result<OrderDto>.Success(response);
    }
}