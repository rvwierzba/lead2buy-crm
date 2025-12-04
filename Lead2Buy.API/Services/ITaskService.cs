// Services/ITasksService.cs
using Lead2Buy.API.DTOs.Task;
using Lead2Buy.API.Models;

namespace Lead2Buy.API.Services
{

    public interface ITaskService
    {
        Task<List<CrmTask>> GetTasksAsync(Guid? contactId = null, string? status = null);

        Task<CrmTask?> GetTaskByIdAsync(Guid id);

        Task<CrmTask> CreateTaskAsync(CreateTaskDto dto);

        Task<CrmTask?> UpdateTaskAsync(Guid id, UpdateTaskDto dto);
        
        Task<bool> DeleteTaskAsync(Guid id);
    }

}


