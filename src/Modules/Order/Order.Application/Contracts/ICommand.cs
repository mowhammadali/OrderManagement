using MediatR;
using OrderManagement.Shared.Result;

namespace Order.Application.Contracts;

public interface ICommand : IRequest<Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}