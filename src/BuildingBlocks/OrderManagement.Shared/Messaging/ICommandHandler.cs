using MediatR;
using OrderManagement.Shared.Result;

namespace OrderManagement.Shared.Messaging;

public interface ICommandHandler<TCommand>
    : IRequestHandler<TCommand, Result.Result>
    where TCommand : ICommand
{
}

public interface ICommandHandler<TCommand, TResponse>
    : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>
{
}