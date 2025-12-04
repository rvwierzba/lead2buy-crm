using System;

namespace Lead2Buy.API.DTOs.Task
{
    /// <summary>
    /// Representa uma tarefa retornada pela API.
    /// </summary>
    public class TaskDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public Guid ContactId { get; set; }
    }
}
