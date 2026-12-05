using EventManagement.Domain.Enums;
using EventManagement.Domain.Rules;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Services;

internal static class WaitlistPromoter
{
    // Locks the event row until the current transaction ends,
    // so concurrent bookings for the same event are processed one at a time.
    public static Task LockEventAsync(AppDbContext db, int eventId) =>
        db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT Id FROM Events WITH (UPDLOCK, ROWLOCK) WHERE Id = {eventId}");

    // Moves waitlisted bookings (oldest first) into any free confirmed seats.
    public static async Task PromoteAsync(AppDbContext db, int eventId)
    {
        var ownTx = db.Database.CurrentTransaction is null
            ? await db.Database.BeginTransactionAsync()
            : null;
        try
        {
            await LockEventAsync(db, eventId);

            var capacity = await db.Events.Where(e => e.Id == eventId)
                .Select(e => e.Capacity).FirstAsync();
            var confirmed = await db.Bookings.CountAsync(b =>
                b.EventId == eventId && b.Status == BookingStatus.Confirmed);
            var waitlisted = await db.Bookings.CountAsync(b =>
                b.EventId == eventId && b.Status == BookingStatus.Waitlisted);

            var slots = BookingRules.SlotsToPromote(capacity, confirmed, waitlisted);
            if (slots > 0)
            {
                var next = await db.Bookings
                    .Where(b => b.EventId == eventId && b.Status == BookingStatus.Waitlisted)
                    .OrderBy(b => b.BookedAt).ThenBy(b => b.Id)
                    .Take(slots)
                    .ToListAsync();
                foreach (var booking in next) booking.Status = BookingStatus.Confirmed;
                await db.SaveChangesAsync();
            }

            if (ownTx is not null) await ownTx.CommitAsync();
        }
        finally
        {
            if (ownTx is not null) await ownTx.DisposeAsync();
        }
    }
}
