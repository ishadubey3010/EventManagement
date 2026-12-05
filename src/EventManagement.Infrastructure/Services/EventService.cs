using EventManagement.Application.Common;
using EventManagement.Application.Events;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Services;

public class EventService(AppDbContext db) : IEventService
{
    public Task<PagedResult<EventDto>> GetPublishedAsync(EventQuery query) =>
        PageAsync(db.Events.Where(e => e.Status == EventStatus.Published), query);

    public Task<PagedResult<EventDto>> GetMineAsync(string userId, bool isAdmin, EventQuery query)
    {
        IQueryable<Event> events = db.Events;
        if (!isAdmin) events = events.Where(e => e.OrganiserId == userId);
        return PageAsync(events, query);
    }

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync() =>
        await db.Categories.OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name)).ToListAsync();

    public async Task<Result<EventDto>> GetByIdAsync(int id, string userId, bool isAdmin)
    {
        var dto = await Project(db.Events.Where(e => e.Id == id)).FirstOrDefaultAsync();
        var visible = dto is not null &&
            (dto.Status == EventStatus.Published || isAdmin || dto.OrganiserId == userId);
        return visible
            ? Result<EventDto>.Ok(dto!)
            : Result<EventDto>.Fail(ErrorKind.NotFound, "Event not found.");
    }

    public async Task<Result<EventDto>> CreateAsync(EventRequest r, string organiserId)
    {
        var error = await ValidateAsync(r);
        if (error is null && r.StartDate <= DateTime.UtcNow)
            error = "Start date must be in the future.";
        if (error is not null)
            return Result<EventDto>.Fail(ErrorKind.Validation, error);

        var ev = new Event
        {
            Title = r.Title.Trim(),
            Description = r.Description ?? string.Empty,
            Venue = r.Venue.Trim(),
            StartDate = r.StartDate,
            EndDate = r.EndDate,
            Capacity = r.Capacity,
            CategoryId = r.CategoryId,
            OrganiserId = organiserId
        };
        db.Events.Add(ev);
        await db.SaveChangesAsync();
        return Result<EventDto>.Ok(await LoadAsync(ev.Id));
    }

    public async Task<Result<EventDto>> UpdateAsync(int id, EventRequest r, string userId, bool isAdmin)
    {
        var ev = await db.Events.FindAsync(id);
        if (ev is null) return NotFound<EventDto>();
        if (!CanManage(ev, userId, isAdmin)) return Forbidden<EventDto>();
        if (ev.Status is EventStatus.Cancelled or EventStatus.Completed)
            return Result<EventDto>.Fail(ErrorKind.Conflict, "Cancelled or completed events cannot be edited.");

        var error = await ValidateAsync(r);
        if (error is null)
        {
            var confirmed = await db.Bookings.CountAsync(b =>
                b.EventId == id && b.Status == BookingStatus.Confirmed);
            if (r.Capacity < confirmed)
                error = $"Capacity cannot be below the {confirmed} confirmed bookings.";
        }
        if (error is not null)
            return Result<EventDto>.Fail(ErrorKind.Validation, error);

        ev.Title = r.Title.Trim();
        ev.Description = r.Description ?? string.Empty;
        ev.Venue = r.Venue.Trim();
        ev.StartDate = r.StartDate;
        ev.EndDate = r.EndDate;
        ev.Capacity = r.Capacity;
        ev.CategoryId = r.CategoryId;
        await db.SaveChangesAsync();
        await WaitlistPromoter.PromoteAsync(db, id);
        return Result<EventDto>.Ok(await LoadAsync(id));
    }

    public async Task<Result<bool>> DeleteAsync(int id, string userId, bool isAdmin)
    {
        var ev = await db.Events.FindAsync(id);
        if (ev is null) return NotFound<bool>();
        if (!CanManage(ev, userId, isAdmin)) return Forbidden<bool>();
        if (await db.Bookings.AnyAsync(b => b.EventId == id))
            return Result<bool>.Fail(ErrorKind.Conflict, "Event has bookings. Cancel it instead of deleting.");

        db.Events.Remove(ev);
        await db.SaveChangesAsync();
        return Result<bool>.Ok(true);
    }

    public async Task<Result<EventDto>> PublishAsync(int id, string userId, bool isAdmin)
    {
        var ev = await db.Events.FindAsync(id);
        if (ev is null) return NotFound<EventDto>();
        if (!CanManage(ev, userId, isAdmin)) return Forbidden<EventDto>();
        if (ev.Status != EventStatus.Draft)
            return Result<EventDto>.Fail(ErrorKind.Conflict, "Only draft events can be published.");
        if (ev.StartDate <= DateTime.UtcNow)
            return Result<EventDto>.Fail(ErrorKind.Validation, "Cannot publish an event that has already started.");

        ev.Status = EventStatus.Published;
        await db.SaveChangesAsync();
        return Result<EventDto>.Ok(await LoadAsync(id));
    }

    public async Task<Result<EventDto>> CancelAsync(int id, string userId, bool isAdmin)
    {
        var ev = await db.Events.FindAsync(id);
        if (ev is null) return NotFound<EventDto>();
        if (!CanManage(ev, userId, isAdmin)) return Forbidden<EventDto>();
        if (ev.Status is not (EventStatus.Draft or EventStatus.Published))
            return Result<EventDto>.Fail(ErrorKind.Conflict, "Only draft or published events can be cancelled.");

        ev.Status = EventStatus.Cancelled;
        await db.SaveChangesAsync();
        await db.Bookings
            .Where(b => b.EventId == id && b.Status != BookingStatus.Cancelled)
            .ExecuteUpdateAsync(s => s.SetProperty(b => b.Status, BookingStatus.Cancelled));
        return Result<EventDto>.Ok(await LoadAsync(id));
    }

    // ---------- helpers ----------

    private static bool CanManage(Event ev, string userId, bool isAdmin) =>
        isAdmin || ev.OrganiserId == userId;

    private static Result<T> NotFound<T>() =>
        Result<T>.Fail(ErrorKind.NotFound, "Event not found.");

    private static Result<T> Forbidden<T>() =>
        Result<T>.Fail(ErrorKind.Forbidden, "You can only manage your own events.");

    private async Task<string?> ValidateAsync(EventRequest r)
    {
        if (r.EndDate <= r.StartDate) return "End date must be after start date.";
        if (!await db.Categories.AnyAsync(c => c.Id == r.CategoryId)) return "Category does not exist.";
        return null;
    }

    private Task<EventDto> LoadAsync(int id) =>
        Project(db.Events.Where(e => e.Id == id)).FirstAsync();

    private static IQueryable<EventDto> Project(IQueryable<Event> query) =>
        query.Select(e => new EventDto(
            e.Id, e.Title, e.Description, e.Venue, e.StartDate, e.EndDate, e.Capacity,
            e.Status, e.CategoryId, e.Category!.Name, e.OrganiserId,
            e.Bookings.Count(b => b.Status == BookingStatus.Confirmed),
            e.Bookings.Count(b => b.Status == BookingStatus.Waitlisted)));

    private static async Task<PagedResult<EventDto>> PageAsync(IQueryable<Event> query, EventQuery q)
    {
        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(e => e.Title.Contains(q.Search) || e.Venue.Contains(q.Search));
        if (q.CategoryId.HasValue) query = query.Where(e => e.CategoryId == q.CategoryId);
        if (q.From.HasValue) query = query.Where(e => e.StartDate >= q.From);
        if (q.To.HasValue) query = query.Where(e => e.StartDate <= q.To);

        var page = Math.Max(q.Page, 1);
        var size = Math.Clamp(q.PageSize, 1, 50);
        var total = await query.CountAsync();
        var items = await Project(query.OrderBy(e => e.StartDate).Skip((page - 1) * size).Take(size))
            .ToListAsync();
        return new PagedResult<EventDto>(items, total, page, size);
    }
}

