using EventManagement.Domain.Enums;

namespace EventManagement.Application.Reports;

public record EventUsageDto(
    int EventId, string Title, DateTime StartDate, EventStatus Status,
    int Capacity, int Confirmed, int Waitlisted, int Cancelled, int UtilizationPercent);

public record SummaryDto(
    int TotalUsers, int TotalEvents, int PublishedEvents,
    int ConfirmedBookings, int WaitlistedBookings, int CancelledBookings,
    IReadOnlyList<EventUsageDto> Events);

public interface IReportService
{
    Task<SummaryDto> GetSummaryAsync();
}