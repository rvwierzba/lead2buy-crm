// Services/ILeadsService.cs
using Lead2Buy.API.DTOs.Timeline;

namespace Lead2Buy.API.Services;

public interface ILeadsService
{
    Task<List<TimelineItemDto>> GetTimelineAsync(Guid contactId);
}
