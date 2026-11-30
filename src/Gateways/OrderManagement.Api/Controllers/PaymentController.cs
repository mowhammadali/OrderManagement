using Finance.Application.DTOs.Payment;
using Finance.Application.Features.Payment.Queries.GetAllPayments;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Api.Extensions;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : Controller
{
    private readonly ISender _sender;

    public PaymentController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<List<PaymentDto>>> GetPayments([FromHeader(Name = "X-User-Id")] int? userId)
    {
        if (userId == null)
        {
            return Unauthorized();
        }

        var query = new GetAllPaymentsQuery(userId.Value);
        var response = await _sender.Send(query);

        if (response.IsSuccess)
        {
            return Ok(response.Value);
        }

        return this.ToErrorResult(response.Error);
    }
}