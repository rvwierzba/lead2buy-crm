using Lead2Buy.API.DTOs.BI;

namespace Lead2Buy.API.Services
{
    public interface IMetricsService
    {
        /// <summary>
        /// Resumo do funil: quantos contatos estão em cada etapa.
        /// </summary>
        Task<List<FunnelSummaryDto>> GetFunnelSummaryAsync();

        /// <summary>
        /// Atividades realizadas por usuário nos últimos X dias.
        /// </summary>
        Task<List<UserActivityDto>> GetUserActivitiesAsync(int days = 30);

        /// <summary>
        /// Taxa de conversão: quantos contatos chegaram à última etapa do funil.
        /// </summary>
        Task<double> GetConversionRateAsync();

        /// <summary>
        /// Relatórios globais administrativos (somente Admin).
        /// </summary>
        Task<AdminReportsOverviewDto> GetAdminReportsOverviewAsync();

        /// <summary>
        /// Performance por equipe.
        /// </summary>
        Task<IEnumerable<TeamPerformanceDto>> GetTeamPerformanceAsync(string? team = null);

        /// <summary>
        /// Performance por campanha.
        /// </summary>
        Task<IEnumerable<CampaignPerformanceDto>> GetCampaignPerformanceAsync();

        /// <summary>
        /// Indicadores de conversão.
        /// </summary>
        Task<ConversionIndicatorsDto> GetConversionIndicatorsAsync();
    }
}
