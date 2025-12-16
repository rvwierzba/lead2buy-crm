using System;

namespace Lead2Buy.API.DTOs.Dashboard
{
    /// <summary>
    /// Representa uma tarefa futura exibida no dashboard.
    /// </summary>
    public class UpcomingTaskDto
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Status { get; set; }

        public DateTime DueDate { get; set; }
        
        public string LeadName { get; set; } = "Sem lead";
    }
}
