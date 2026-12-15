using EventManagement.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult FromResult<T>(Result<T> result)
    {
        if (result.Succeeded) return Ok(result.Data);

        var body = new { error = result.Error };
        return result.Kind switch
        {
            ErrorKind.NotFound => NotFound(body),
            ErrorKind.Forbidden => StatusCode(StatusCodes.Status403Forbidden, body),
            ErrorKind.Conflict => Conflict(body),
            _ => BadRequest(body)
        };
    }
}
