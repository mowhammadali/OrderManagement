using MediatR;
using OrderManagement.Shared.Result;

namespace Order.Application.Contracts;

public interface IQueryHandler<TQuery, TResponse>
    : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
{
}