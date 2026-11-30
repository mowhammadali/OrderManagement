using AutoMapper;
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

    public GetAllOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<OrderDto>>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _unitOfWork.Orders.GetAllOrdersAsync(request.UserId);
        
        var result = _mapper.Map<List<OrderDto>>(orders);

        return Result<List<OrderDto>>.Success(result);
    }
}