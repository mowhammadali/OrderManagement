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
    public async Task<IActionResult> GetAllOrdersAsync()
    {
        var query = new GetAllOrdersQuery(3);
        var orders = await _sender.Send(query);
        
        return Ok(orders);
    }
}