using System.ComponentModel.DataAnnotations;
using System;

namespace Lead2Buy.API.Models
{
    public class FunnelStage
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty; // Ex: Lead, Qualificado, Agendamento, etc.

        /// <summary>
        /// Ordem do estágio no funil (1 = primeiro, 2 = segundo...)
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Indica se este é o estágio final do funil.
        /// </summary>
        public bool IsFinal { get; set; }

        /// <summary>
        /// Relacionamento com Leads.
        /// </summary>
        public List<Lead> Leads { get; set; } = new();
    }
}
