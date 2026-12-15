using EventManagement.Application.Bookings;
using EventManagement.Application.Common;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Domain.Rules;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Services;

public class BookingService(AppDbContext db) : IBookingService
{
    public async Task<Result<BookingDto>> BookAsync(int eventId, string userId)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await WaitlistPromoter.LockEventAsync(db, eventId);

        var ev = await db.Events.AsNoTracking()
            .Where(e => e.Id == eventId)
            .Select(e => new { e.Status, e.StartDate, e.Capacity })
            .FirstOrDefaultAsync();

        if (ev is null || ev.Status == EventStatus.Draft)
            return Result<BookingDto>.Fail(ErrorKind.NotFound, "Event not found.");
        if (ev.Status != EventStatus.Published)
            return Result<BookingDto>.Fail(ErrorKind.Conflict, "This event is not open for booking.");
        if (ev.StartDate <= DateTime.UtcNow)
            return Result<BookingDto>.Fail(ErrorKind.Conflict, "Booking is closed: the event has already started.");

        var alreadyBooked = await db.Bookings.AnyAsync(b =>
            b.EventId == eventId && b.UserId == userId && b.Status != BookingStatus.Cancelled);
        if (alreadyBooked)
            return Result<BookingDto>.Fail(ErrorKind.Conflict, "You already have a booking for this event.");

        var confirmed = await db.Bookings.CountAsync(b =>
            b.EventId == eventId && b.Status == BookingStatus.Confirmed);

        var booking = new Booking
        {
            EventId = eventId,
            UserId = userId,
            Status = BookingRules.StatusForNewBooking(ev.Capacity, confirmed),
            BookedAt = DateTime.UtcNow
        };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        return Result<BookingDto>.Ok(await LoadAsync(booking.Id));
    }

    public async Task<Result<BookingDto>> CancelAsync(int bookingId, string userId, bool isAdmin)
    {
        var eventId = await db.Bookings.AsNoTracking()
            .Where(b => b.Id == bookingId)
            .Select(b => (int?)b.EventId)
            .FirstOrDefaultAsync();
        if (eventId is null)
            return Result<BookingDto>.Fail(ErrorKind.NotFound, "Booking not found.");

        await using var tx = await db.Database.BeginTransactionAsync();
        await WaitlistPromoter.LockEventAsync(db, eventId.Value);

        var booking = await db.Bookings.Include(b => b.Event)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
        if (booking is null)
            return Result<BookingDto>.Fail(ErrorKind.NotFound, "Booking not found.");
        if (booking.UserId != userId && !isAdmin)
            return Result<BookingDto>.Fail(ErrorKind.Forbidden, "You can only cancel your own bookings.");
        if (booking.Status == BookingStatus.Cancelled)
            return Result<BookingDto>.Fail(ErrorKind.Conflict, "Booking is already cancelled.");
        if (booking.Event!.StartDate <= DateTime.UtcNow)
            return Result<BookingDto>.Fail(ErrorKind.Conflict, "Cannot cancel after the event has started.");

        var wasConfirmed = booking.Status == BookingStatus.Confirmed;
        booking.Status = BookingStatus.Cancelled;
        await db.SaveChangesAsync();

        if (wasConfirmed)
            await WaitlistPromoter.PromoteAsync(db, eventId.Value);

        await tx.CommitAsync();
        return Result<BookingDto>.Ok(await LoadAsync(bookingId));
    }

    public async Task<IReadOnlyList<BookingDto>> GetMyAsync(string userId) =>
        await Project(db.Bookings
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookedAt))
            .ToListAsync();

    public async Task<Result<IReadOnlyList<AttendeeDto>>> GetForEventAsync(
        int eventId, string userId, bool isAdmin)
    {
        var organiserId = await db.Events.AsNoTracking()
            .Where(e => e.Id == eventId)
            .Select(e => e.OrganiserId)
            .FirstOrDefaultAsync();
        if (organiserId is null)
            return Result<IReadOnlyList<AttendeeDto>>.Fail(ErrorKind.NotFound, "Event not found.");
        if (!isAdmin && organiserId != userId)
            return Result<IReadOnlyList<AttendeeDto>>.Fail(ErrorKind.Forbidden,
                "You can only view bookings for your own events.");

        var list = await (
            from b in db.Bookings.Where(b => b.EventId == eventId)
            join u in db.Users on b.UserId equals u.Id
            orderby b.BookedAt, b.Id
            select new AttendeeDto(b.Id, u.Id, u.FullName, u.Email ?? string.Empty, b.Status, b.BookedAt))
            .ToListAsync();

        return Result<IReadOnlyList<AttendeeDto>>.Ok(list);
    }

    private Task<BookingDto> LoadAsync(int id) =>
        Project(db.Bookings.Where(b => b.Id == id)).FirstAsync();

    private static IQueryable<BookingDto> Project(IQueryable<Booking> query) =>
        query.Select(b => new BookingDto(
            b.Id, b.EventId, b.Event!.Title, b.Event.StartDate, b.Status, b.BookedAt,
            b.Status == BookingStatus.Waitlisted
                ? b.Event.Bookings.Count(o =>
                    o.Status == BookingStatus.Waitlisted &&
                    (o.BookedAt < b.BookedAt || (o.BookedAt == b.BookedAt && o.Id < b.Id))) + 1
                : (int?)null));
}
