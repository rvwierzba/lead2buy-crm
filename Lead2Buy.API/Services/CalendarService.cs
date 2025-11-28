// Services/CalendarService.cs
using Lead2Buy.API.Data;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services;

public class CalendarService : ICalendarService
{
    private readonly AppDbContext _db;

    public CalendarService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<object>> GetUserCalendarAsync(Guid userId, DateTime from, DateTime to)
    {
        var tasks = await _db.CrmTasks
            .Where(t => t.UserId == userId && t.DueDate >= from && t.DueDate <= to)
            .Include(t => t.Contact)
            .OrderBy(t => t.DueDate)
            .Select(t => new
            {
                id = t.Id,
                title = t.Title,
                description = t.Description,
                start = t.DueDate,
                end = t.DueDate,
                isCompleted = t.IsCompleted,
                contactId = t.ContactId,
                contactName = t.Contact != null ? t.Contact.Name : null
            })
            .ToListAsync();

        return tasks.Cast<object>().ToList();
    }

    public async Task<CrmTask> CreateTaskAsync(CrmTask task)
    {
        task.Id = Guid.Empty; // Postgres gera via gen_random_uuid()
        task.CreatedAt = DateTime.UtcNow;

        _db.CrmTasks.Add(task);
        await _db.SaveChangesAsync();
        return task;
    }

    public async Task<CrmTask?> CompleteTaskAsync(Guid taskId)
    {
        var task = await _db.CrmTasks.FindAsync(taskId);
        if (task == null) return null;

        task.IsCompleted = true;
        await _db.SaveChangesAsync();

        _db.UserActivities.Add(new UserActivity
        {
            UserId = task.UserId,
            ContactId = task.ContactId,
            OccurredAt = DateTime.UtcNow,
            ActionType = "TaskCompleted",
            Details = task.Title
        });
        await _db.SaveChangesAsync();

        return task;
    }

    public async Task<bool> DeleteTaskAsync(Guid taskId)
    {
        var task = await _db.CrmTasks.FindAsync(taskId);
        if (task == null) return false;

        _db.CrmTasks.Remove(task);
        await _db.SaveChangesAsync();
        return true;
    }
}
