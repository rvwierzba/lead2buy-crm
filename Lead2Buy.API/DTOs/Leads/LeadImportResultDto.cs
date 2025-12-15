namespace Lead2Buy.API.DTOs.Leads
{
    /// <summary>
    /// Resultado completo da importação de Leads via CSV.
    /// Inclui totais, erros e estatísticas do processo.
    /// </summary>
    public class LeadImportResultDto
    {
        /// <summary>
        /// Total de linhas lidas no arquivo CSV.
        /// </summary>
        public int TotalRows { get; set; }

        /// <summary>
        /// Quantidade de leads importados com sucesso.
        /// </summary>
        public int ImportedCount { get; set; }

        /// <summary>
        /// Quantidade de linhas ignoradas ou com erro.
        /// </summary>
        public int SkippedCount { get; set; }

        /// <summary>
        /// Lista de mensagens de erro detalhadas.
        /// </summary>
        public List<string> Errors { get; set; } = new();
    }
}
