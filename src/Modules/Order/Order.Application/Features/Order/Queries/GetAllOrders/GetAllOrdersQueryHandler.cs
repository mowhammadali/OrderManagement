using Order.Application.Abstractions.Persistence;
using Order.Application.Contracts;
using OrderManagement.Shared.Result;
using OrderEntitiy = Order.Domain.Entities.Order;

namespace Order.Application.Features.Order.Queries.GetAllOrders;

public class GetAllOrdersQueryHandler
    : IQueryHandler<GetAllOrdersQuery, List<OrderEntitiy>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllOrdersQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<OrderEntitiy>>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _unitOfWork.Orders.GetAllOrdersAsync(request.UserId);

        return Result<List<OrderEntitiy>>.Success(orders);
    }
}