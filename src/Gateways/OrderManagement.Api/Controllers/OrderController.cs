using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.Application.DTOs.Order;
using Order.Application.DTOs.OrderItem;
using Order.Application.Features.Order.Commands.AddItemToCart;
using Order.Application.Features.Order.Commands.ConfirmOrder;
using Order.Application.Features.Order.Commands.RemoveItem;
using Order.Application.Features.Order.Queries.GetAllOrders;
using Order.Application.Features.Order.Queries.GetOrder;
using OrderManagement.Api.Extensions;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : Controller
{
    private readonly ISender _sender;

    public OrderController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("cart/items")]
    public async Task<ActionResult<Guid>> AddItemToCartAsync([FromHeader(Name = "X-User-Id")] int? userId,
        [FromBody] AddItemDto request)
    {
        if (userId == null)
        {
            return Unauthorized();
        }

        var command = new AddItemToCartCommand(request, userId.Value);
        var response = await _sender.Send(command);

        if (response.IsSuccess)
        {
            return Ok(response.Value);
        }

        return this.ToErrorResult(response.Error);
    }

    [HttpPost("cart/{orderId}")]
    public async Task<ActionResult<OrderDto>> GetOrderByIdAsync([FromHeader(Name = "X-User-Id")] int? userId,
        [FromRoute] Guid orderId)
    {
        if (userId is null)
        {
            return Unauthorized();
        }

        var command = new GetOrderQuery(orderId, userId.Value);
        var response = await _sender.Send(command);

        if (response.IsSuccess)
        {
            return Ok(response.Value);
        }

        return this.ToErrorResult(response.Error);
    }

    [HttpPost("confirm")]
    public async Task<IActionResult> ConfirmOrderAsync([FromHeader(Name = "X-User-Id")] int? userId,
        [FromBody] ConfirmOrderDto reques)
    {
        if (userId is null)
        {
            return Unauthorized();
        }

        var command = new ConfirmedOrderCommand(userId.Value, reques.OrderId);
        var response = await _sender.Send(command);

        if (response.IsSuccess)
        {
            return Ok("The order has been confirmed");
        }

        return this.ToErrorResult(response.Error);
    }

    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderDto>>> GetAllOrdersAsync([FromHeader(Name = "X-User-Id")] int? userId)
    {
        if (userId is null)
        {
            return Unauthorized();
        }

        var query = new GetAllOrdersQuery(userId.Value);
        var response = await _sender.Send(query);

        if (response.IsSuccess)
        {
            return Ok(response.Value);
        }

        return this.ToErrorResult(response.Error);
    }

    [HttpDelete("cart/items/{itemId}")]
    public async Task<IActionResult> RemoveItemAsync([FromHeader(Name = "X-User-Id")] int? userId,
        [FromRoute] Guid itemId)
    {
        if (userId is null)
        {
            return Unauthorized();
        }

        var command = new RemoveItemCommand(itemId, userId.Value);
        var response = await _sender.Send(command);

        if (response.IsSuccess)
        {
            return NoContent();
        }

        return this.ToErrorResult(response.Error);
    }
}