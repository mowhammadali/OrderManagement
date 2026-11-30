using Microsoft.AspNetCore.Mvc;
using OrderManagement.Shared.Result;

namespace OrderManagement.Api.Extensions;

public static class ResultExtensions
{
    public static ActionResult ToErrorResult(
        this ControllerBase controller,
        Error error)
    {
        return error.Code switch
        {
            "NotFound" => controller.NotFound(error),

            "Unauthorized" => controller.Unauthorized(error),

            "Forbidden" => controller.StatusCode(403, error),

            "Conflict" => controller.Conflict(error),

            "BadRequest" => controller.BadRequest(error),

            _ => controller.BadRequest(error)
        };
    }
}