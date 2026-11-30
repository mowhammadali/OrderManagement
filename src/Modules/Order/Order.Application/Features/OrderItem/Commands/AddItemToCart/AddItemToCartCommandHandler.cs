using Order.Application.Contracts;
using OrderManagement.Shared.Result;

namespace Order.Application.Features.OrderItem.Commands.AddItemToCart;

public class AddItemToCartCommandHandler : ICommandHandler<AddItemToCartCommand , Guid>
{
    public Task<Result<Guid>> Handle(AddItemToCartCommand command, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}