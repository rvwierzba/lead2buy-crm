using System;
namespace Lead2Buy.API.DTOs.Dashboard
{
    /// <summary>
    /// Estatísticas gerais do dashboard.
    /// </summary>
    public class DashboardStatsDto
    {
        /// <summary>Total de leads cadastrados.</summary>
        public int TotalLeads { get; set; }

        /// <summary>Quantidade de oportunidades (proposta ou negociação).</summary>
        public int Opportunities { get; set; }

        /// <summary>Quantidade de leads convertidos.</summary>
        public int ConvertedLeads { get; set; }

        /// <summary>Taxa de conversão em %.</summary>
        public double ConversionRate { get; set; }

        /// <summary>Tarefas pendentes.</summary>
        public int PendingTasks { get; set; }

        /// <summary>Novos contatos criados neste mês.</summary>
        public int NewContactsThisMonth { get; set; }
    }
}
