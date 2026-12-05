using System.Security.Claims;
using EventManagement.Application.Events;
using EventManagement.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(IEventService events) : ApiControllerBase
{
    private const string Managers = $"{Roles.Admin},{Roles.Organiser}";

    private string UserId => User.FindFirstValue("sub") ?? string.Empty;
    private bool IsAdmin => User.IsInRole(Roles.Admin);

    [HttpGet]
    public async Task<IActionResult> GetPublished([FromQuery] EventQuery query) =>
        Ok(await events.GetPublishedAsync(query));

    [Authorize(Roles = Managers)]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine([FromQuery] EventQuery query) =>
        Ok(await events.GetMineAsync(UserId, IsAdmin, query));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        FromResult(await events.GetByIdAsync(id, UserId, IsAdmin));

    [Authorize(Roles = Managers)]
    [HttpPost]
    public async Task<IActionResult> Create(EventRequest request)
    {
        var result = await events.CreateAsync(request, UserId);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data)
            : FromResult(result);
    }

    [Authorize(Roles = Managers)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EventRequest request) =>
        FromResult(await events.UpdateAsync(id, request, UserId, IsAdmin));

    [Authorize(Roles = Managers)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await events.DeleteAsync(id, UserId, IsAdmin);
        return result.Succeeded ? NoContent() : FromResult(result);
    }

    [Authorize(Roles = Managers)]
    [HttpPost("{id:int}/publish")]
    public async Task<IActionResult> Publish(int id) =>
        FromResult(await events.PublishAsync(id, UserId, IsAdmin));

    [Authorize(Roles = Managers)]
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id) =>
        FromResult(await events.CancelAsync(id, UserId, IsAdmin));
}
