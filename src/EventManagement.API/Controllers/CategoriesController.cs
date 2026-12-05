using EventManagement.Application.Events;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(IEventService events) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await events.GetCategoriesAsync());
}
