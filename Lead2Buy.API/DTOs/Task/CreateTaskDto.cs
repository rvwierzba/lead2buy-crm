using System;
using System.ComponentModel.DataAnnotations;

namespace Lead2Buy.API.DTOs.Task
{
    public class CreateTaskDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string Status { get; set; } = "Pending";

        [Required]
        public DateTime DueDate { get; set; }

        // ✅ Agora a tarefa é vinculada a um LEAD
        [Required]
        public Guid LeadId { get; set; } = Guid.Empty;
    }
}
