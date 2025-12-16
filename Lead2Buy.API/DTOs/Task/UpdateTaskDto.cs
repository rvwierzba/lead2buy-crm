using System;
using System.ComponentModel.DataAnnotations;

namespace Lead2Buy.API.DTOs.Task
{
    public class UpdateTaskDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Status { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public bool IsCompleted { get; set; }
        
        public string LeadName { get; set; } = "Sem lead";
    }
}