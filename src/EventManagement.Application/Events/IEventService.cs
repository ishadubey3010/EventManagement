using EventManagement.Application.Common;

namespace EventManagement.Application.Events;

public interface IEventService
{
    Task<PagedResult<EventDto>> GetPublishedAsync(EventQuery query);
    Task<PagedResult<EventDto>> GetMineAsync(string userId, bool isAdmin, EventQuery query);
    Task<Result<EventDto>> GetByIdAsync(int id, string userId, bool isAdmin);
    Task<Result<EventDto>> CreateAsync(EventRequest request, string organiserId);
    Task<Result<EventDto>> UpdateAsync(int id, EventRequest request, string userId, bool isAdmin);
    Task<Result<bool>> DeleteAsync(int id, string userId, bool isAdmin);
    Task<Result<EventDto>> PublishAsync(int id, string userId, bool isAdmin);
    Task<Result<EventDto>> CancelAsync(int id, string userId, bool isAdmin);
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync();
}
