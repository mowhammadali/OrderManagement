using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.Application.Features.Order.Queries.GetAllOrders;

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

    [HttpGet("orders")]
    public async Task<IActionResult> GetAllOrdersAsync([FromHeader(Name = "X-User-Id")] int? userId = null)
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

        return BadRequest(response.Error.Message);
    }
}