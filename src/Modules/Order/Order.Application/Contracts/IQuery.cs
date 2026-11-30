using MediatR;
using OrderManagement.Shared.Result;

namespace Order.Application.Contracts;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}