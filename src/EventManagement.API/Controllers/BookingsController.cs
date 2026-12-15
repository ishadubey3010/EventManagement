using System.Security.Claims;
using EventManagement.Application.Bookings;
using EventManagement.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[ApiController]
[Authorize]
public class BookingsController(IBookingService bookings) : ApiControllerBase
{
    private const string Managers = $"{Roles.Admin},{Roles.Organiser}";

    private string UserId => User.FindFirstValue("sub") ?? string.Empty;
    private bool IsAdmin => User.IsInRole(Roles.Admin);

    [HttpPost("api/bookings")]
    public async Task<IActionResult> Book(CreateBookingRequest request)
    {
        var result = await bookings.BookAsync(request.EventId, UserId);
        return result.Succeeded
            ? StatusCode(StatusCodes.Status201Created, result.Data)
            : FromResult(result);
    }

    [HttpGet("api/bookings/my")]
    public async Task<IActionResult> My() => Ok(await bookings.GetMyAsync(UserId));

    [HttpPost("api/bookings/{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id) =>
        FromResult(await bookings.CancelAsync(id, UserId, IsAdmin));

    [Authorize(Roles = Managers)]
    [HttpGet("api/events/{eventId:int}/bookings")]
    public async Task<IActionResult> ForEvent(int eventId) =>
        FromResult(await bookings.GetForEventAsync(eventId, UserId, IsAdmin));
}
