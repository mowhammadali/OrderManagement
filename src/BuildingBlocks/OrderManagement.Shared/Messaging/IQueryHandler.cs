using MediatR;
using OrderManagement.Shared.Result;

namespace OrderManagement.Shared.Messaging;

public interface IQueryHandler<TQuery, TResponse>
    : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
{
}