// Services/ICalendarService.cs
using Lead2Buy.API.Models;

namespace Lead2Buy.API.Services;

public interface ICalendarService
{
    Task<List<object>> GetUserCalendarAsync(Guid userId, DateTime from, DateTime to);
    Task<CrmTask> CreateTaskAsync(CrmTask task);
    Task<CrmTask?> CompleteTaskAsync(Guid taskId);
    Task<bool> DeleteTaskAsync(Guid taskId);
}
