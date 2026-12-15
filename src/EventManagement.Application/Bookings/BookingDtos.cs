using System.ComponentModel.DataAnnotations;
using EventManagement.Application.Common;
using EventManagement.Domain.Enums;

namespace EventManagement.Application.Bookings;

public record CreateBookingRequest([Range(1, int.MaxValue)] int EventId);

public record BookingDto(
    int Id, int EventId, string EventTitle, DateTime EventStartDate,
    BookingStatus Status, DateTime BookedAt, int? WaitlistPosition);

public record AttendeeDto(
    int BookingId, string UserId, string FullName, string Email,
    BookingStatus Status, DateTime BookedAt);

public interface IBookingService
{
    Task<Result<BookingDto>> BookAsync(int eventId, string userId);
    Task<Result<BookingDto>> CancelAsync(int bookingId, string userId, bool isAdmin);
    Task<IReadOnlyList<BookingDto>> GetMyAsync(string userId);
    Task<Result<IReadOnlyList<AttendeeDto>>> GetForEventAsync(int eventId, string userId, bool isAdmin);
}
