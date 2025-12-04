using System;

namespace Lead2Buy.API.DTOs.BI
{
    /// <summary>
    /// Resumo de contatos por etapa do funil.
    /// </summary>
    public class FunnelSummaryDto
    {
        public Guid StageId { get; set; }
        public int Count { get; set; }
    }
}
