using System.ComponentModel.DataAnnotations;
using System;

namespace Lead2Buy.API.DTOs.Contact
{
    public class UpdateContactDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Email { get; set; }

        public string? Source { get; set; }
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Cep { get; set; }
        public string? Street { get; set; }
        public string? Number { get; set; }
        public string? Neighborhood { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Observations { get; set; }

        // ✅ Permite mover o contato no funil
        public Guid? FunnelStageId { get; set; }

        // ✅ Opcional — só adicione se quiser permitir alterar o responsável
        public Guid? ResponsibleUserId { get; set; }
    }
}
