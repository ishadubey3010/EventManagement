using EventManagement.Application.Reports;
using EventManagement.Domain.Enums;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Services;

public class ReportService(AppDbContext db) : IReportService
{
    public async Task<SummaryDto> GetSummaryAsync()
    {
        var events = await db.Events.AsNoTracking()
            .OrderBy(e => e.StartDate)
            .Select(e => new
            {
                e.Id, e.Title, e.StartDate, e.Status, e.Capacity,
                Confirmed = e.Bookings.Count(b => b.Status == BookingStatus.Confirmed),
                Waitlisted = e.Bookings.Count(b => b.Status == BookingStatus.Waitlisted),
                Cancelled = e.Bookings.Count(b => b.Status == BookingStatus.Cancelled)
            })
            .ToListAsync();

        var rows = events.Select(e => new EventUsageDto(
            e.Id, e.Title, e.StartDate, e.Status, e.Capacity,
            e.Confirmed, e.Waitlisted, e.Cancelled,
            e.Capacity == 0 ? 0 : (int)Math.Round(100.0 * e.Confirmed / e.Capacity))).ToList();

        return new SummaryDto(
            await db.Users.CountAsync(),
            rows.Count,
            rows.Count(r => r.Status == EventStatus.Published),
            rows.Sum(r => r.Confirmed),
            rows.Sum(r => r.Waitlisted),
            rows.Sum(r => r.Cancelled),
            rows);
    }
}