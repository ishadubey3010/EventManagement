using System.ComponentModel.DataAnnotations;
using EventManagement.Domain.Enums;

namespace EventManagement.Application.Events;

public record CategoryDto(int Id, string Name);

public record EventDto(
    int Id, string Title, string Description, string Venue,
    DateTime StartDate, DateTime EndDate, int Capacity, EventStatus Status,
    int CategoryId, string CategoryName, string OrganiserId,
    int ConfirmedCount, int WaitlistCount);

public record EventRequest(
    [Required, StringLength(200)] string Title,
    [StringLength(4000)] string? Description,
    [Required, StringLength(200)] string Venue,
    DateTime StartDate,
    DateTime EndDate,
    [Range(1, 100000)] int Capacity,
    int CategoryId);

public class EventQuery
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
