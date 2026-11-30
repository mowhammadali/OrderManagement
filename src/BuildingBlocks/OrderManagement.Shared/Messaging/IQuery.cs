using MediatR;
using OrderManagement.Shared.Result;
namespace OrderManagement.Shared.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}