namespace Lead2Buy.API.DTOs.Leads
{
    /// <summary>
    /// DTO flexível para importação de Leads via CSV.
    /// Todos os campos são opcionais para permitir importações parciais.
    /// </summary>
    public class LeadImportDto
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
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

        /// <summary>
        /// Nome da etapa do funil (ex: "Lead", "Qualificado", "Contato Feito").
        /// </summary>
        public string? FunnelStage { get; set; }
    }
}
