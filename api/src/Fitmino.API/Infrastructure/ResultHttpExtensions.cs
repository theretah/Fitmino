using Fitmino.Application.Messaging;
using Microsoft.AspNetCore.Mvc;

namespace Fitmino.API.Infrastructure;

public static class ResultHttpExtensions
{
    public static ActionResult<T> ToActionResult<T>(
        this Result<T> result,
        ControllerBase controller
    )
    {
        if (result.IsSuccess)
            return controller.Ok(result.Value);
        var message = result.Error?.Message ?? "The operation failed.";
        return message.Contains("not found", StringComparison.OrdinalIgnoreCase)
            ? controller.NotFound(new { message })
            : controller.BadRequest(new { message });
    }

    public static ActionResult ToActionResult(this Result result, ControllerBase controller)
    {
        if (result.IsSuccess)
            return controller.NoContent();
        var message = result.Error?.Message ?? "The operation failed.";
        return message.Contains("not found", StringComparison.OrdinalIgnoreCase)
            ? controller.NotFound(new { message })
            : controller.BadRequest(new { message });
    }
}
