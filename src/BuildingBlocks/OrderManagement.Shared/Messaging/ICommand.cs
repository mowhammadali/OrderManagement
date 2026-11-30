using MediatR;
using OrderManagement.Shared.Result;

namespace OrderManagement.Shared.Messaging;

public interface ICommand : IRequest<Result.Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}