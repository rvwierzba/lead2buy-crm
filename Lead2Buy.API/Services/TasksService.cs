// Services/TasksService.cs
using Lead2Buy.API.Data;
using Lead2Buy.API.Dtos.Task;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services;

public class TasksService : ITasksService
{
    private readonly AppDbContext _db;

    public TasksService(AppDbContext db) => _db = db;

    public async Task<List<CrmTask>> GetTasksAsync(Guid? contactId = null, string? status = null)
    {
        var query = _db.CrmTasks.AsQueryable();

        if (contactId.HasValue)
            query = query.Where(t => t.ContactId == contactId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status == status);

        return await query.OrderByDescending(t => t.DueDate).ToListAsync();
    }

    public async Task<CrmTask?> GetTaskByIdAsync(Guid id)
    {
        return await _db.CrmTasks.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<CrmTask> CreateTaskAsync(CreateTaskDto dto)
    {
        var task = new CrmTask
        {
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            DueDate = dto.DueDate,
            ContactId = dto.ContactId,
            CreatedAt = DateTime.UtcNow
        };

        _db.CrmTasks.Add(task);
        await _db.SaveChangesAsync();
        return task;
    }

    public async Task<CrmTask?> UpdateTaskAsync(Guid id, UpdateTaskDto dto)
    {
        var task = await _db.CrmTasks.FindAsync(id);
        if (task is null) return null;

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Status = dto.Status;
        task.DueDate = dto.DueDate;

        await _db.SaveChangesAsync();
        return task;
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        var task = await _db.CrmTasks.FindAsync(id);
        if (task is null) return false;

        _db.CrmTasks.Remove(task);
        await _db.SaveChangesAsync();
        return true;
    }
}
