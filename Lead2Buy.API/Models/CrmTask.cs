using System.ComponentModel.DataAnnotations;
using System;

namespace Lead2Buy.API.Models
{
    public class CrmTask
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime DueDate { get; set; }

        public bool IsCompleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ✅ RELACIONAMENTO CORRIGIDO PARA LEADS
        public Guid LeadId { get; set; }
        public Lead? Lead { get; set; }

        // ✅ Usuário responsável
        public Guid UserId { get; set; }
        public User? User { get; set; }
    }
}
