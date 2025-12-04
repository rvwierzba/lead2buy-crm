using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Task;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _db;

        public TaskService(AppDbContext db) => _db = db;

        // Retorna todas as tarefas (com filtros opcionais)
        public async Task<List<CrmTask>> GetTasksAsync(Guid? contactId = null, string? status = null)
        {
            var query = _db.CrmTasks.AsQueryable();

            if (contactId.HasValue)
                query = query.Where(t => t.ContactId == contactId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(t => t.Status == status);

            return await query.OrderByDescending(t => t.DueDate).ToListAsync();
        }

        // Busca tarefa por ID
        public async Task<CrmTask?> GetTaskByIdAsync(Guid id)
        {
            return await _db.CrmTasks.FirstOrDefaultAsync(t => t.Id == id);
        }

        // Cria nova tarefa
        public async Task<CrmTask> CreateTaskAsync(CreateTaskDto dto)
        {
            var task = new CrmTask
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description ?? string.Empty,
                Status = dto.Status ?? "Pending",
                DueDate = dto.DueDate,
                ContactId = dto.ContactId,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };

            _db.CrmTasks.Add(task);
            await _db.SaveChangesAsync();
            return task;
        }

        // Atualiza tarefa existente
        public async Task<CrmTask?> UpdateTaskAsync(Guid id, UpdateTaskDto dto)
        {
            var task = await _db.CrmTasks.FindAsync(id);
            if (task is null) return null;

            task.Title = dto.Title;
            task.Description = dto.Description ?? task.Description;
            task.Status = dto.Status ?? task.Status;
            task.DueDate = dto.DueDate;
            task.IsCompleted = dto.IsCompleted;

            await _db.SaveChangesAsync();
            return task;
        }

        // Deleta tarefa
        public async Task<bool> DeleteTaskAsync(Guid id)
        {
            var task = await _db.CrmTasks.FindAsync(id);
            if (task is null) return false;

            _db.CrmTasks.Remove(task);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
