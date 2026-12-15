using EventManagement.Application.Common;
using EventManagement.Application.Events;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Infrastructure.Services;
using EventManagement.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EventManagement.Tests.Services;

public class EventServiceTests : IDisposable
{
    private readonly TestDb _db = new();
    private readonly EventService _service;

    public EventServiceTests() => _service = new EventService(_db.Context);

    public void Dispose() => _db.Dispose();

    private static EventRequest Request(
        int categoryId = 1, DateTime? start = null, DateTime? end = null, int capacity = 10)
    {
        var s = start ?? DateTime.UtcNow.AddDays(30);
        return new EventRequest("Test Event", "desc", "Hall A", s, end ?? s.AddHours(2), capacity, categoryId);
    }

    [Fact]
    public async Task Create_ValidRequest_CreatesDraftOwnedByOrganiser()
    {
        var result = await _service.CreateAsync(Request(), "org-1");

        Assert.True(result.Succeeded);
        Assert.Equal(EventStatus.Draft, result.Data!.Status);
        Assert.Equal("org-1", result.Data.OrganiserId);
    }

    [Fact]
    public async Task Create_EndBeforeStart_ReturnsValidationError()
    {
        var start = DateTime.UtcNow.AddDays(10);
        var result = await _service.CreateAsync(Request(start: start, end: start.AddHours(-1)), "org-1");

        Assert.False(result.Succeeded);
        Assert.Equal(ErrorKind.Validation, result.Kind);
    }

    [Fact]
    public async Task Create_StartInThePast_ReturnsValidationError()
    {
        var result = await _service.CreateAsync(Request(start: DateTime.UtcNow.AddDays(-1)), "org-1");

        Assert.False(result.Succeeded);
        Assert.Equal(ErrorKind.Validation, result.Kind);
    }

    [Fact]
    public async Task Create_UnknownCategory_ReturnsValidationError()
    {
        var result = await _service.CreateAsync(Request(categoryId: 999), "org-1");

        Assert.False(result.Succeeded);
        Assert.Equal(ErrorKind.Validation, result.Kind);
    }

    [Fact]
    public async Task GetById_Draft_IsHiddenFromOtherUsers()
    {
        var created = (await _service.CreateAsync(Request(), "org-1")).Data!;

        var other = await _service.GetByIdAsync(created.Id, "someone-else", isAdmin: false);
        var owner = await _service.GetByIdAsync(created.Id, "org-1", isAdmin: false);
        var admin = await _service.GetByIdAsync(created.Id, "admin-1", isAdmin: true);

        Assert.False(other.Succeeded);
        Assert.Equal(ErrorKind.NotFound, other.Kind);
        Assert.True(owner.Succeeded);
        Assert.True(admin.Succeeded);
    }

    [Fact]
    public async Task Publish_ByAnotherOrganiser_ReturnsForbidden()
    {
        var created = (await _service.CreateAsync(Request(), "org-1")).Data!;

        var result = await _service.PublishAsync(created.Id, "org-2", isAdmin: false);

        Assert.False(result.Succeeded);
        Assert.Equal(ErrorKind.Forbidden, result.Kind);
    }

    [Fact]
    public async Task Publish_Draft_AppearsInPublicList()
    {
        var created = (await _service.CreateAsync(Request(), "org-1")).Data!;
        var before = await _service.GetPublishedAsync(new EventQuery());

        var published = await _service.PublishAsync(created.Id, "org-1", isAdmin: false);
        var after = await _service.GetPublishedAsync(new EventQuery());

        Assert.Equal(0, before.Total);
        Assert.True(published.Succeeded);
        Assert.Equal(EventStatus.Published, published.Data!.Status);
        Assert.Equal(1, after.Total);
    }

    [Fact]
    public async Task Cancel_PublishedEvent_CancelsAllItsBookings()
    {
        var created = (await _service.CreateAsync(Request(), "org-1")).Data!;
        await _service.PublishAsync(created.Id, "org-1", isAdmin: false);

        _db.Context.Bookings.AddRange(
            new Booking { EventId = created.Id, UserId = "u1", Status = BookingStatus.Confirmed },
            new Booking { EventId = created.Id, UserId = "u2", Status = BookingStatus.Waitlisted });
        await _db.Context.SaveChangesAsync();

        var result = await _service.CancelAsync(created.Id, "org-1", isAdmin: false);

        Assert.True(result.Succeeded);
        Assert.Equal(EventStatus.Cancelled, result.Data!.Status);
        var bookings = await _db.Context.Bookings.AsNoTracking()
            .Where(b => b.EventId == created.Id).ToListAsync();
        Assert.All(bookings, b => Assert.Equal(BookingStatus.Cancelled, b.Status));
    }

    [Fact]
    public async Task Delete_EventWithBookings_ReturnsConflict()
    {
        var created = (await _service.CreateAsync(Request(), "org-1")).Data!;
        _db.Context.Bookings.Add(
            new Booking { EventId = created.Id, UserId = "u1", Status = BookingStatus.Confirmed });
        await _db.Context.SaveChangesAsync();

        var result = await _service.DeleteAsync(created.Id, "org-1", isAdmin: false);

        Assert.False(result.Succeeded);
        Assert.Equal(ErrorKind.Conflict, result.Kind);
    }
}
