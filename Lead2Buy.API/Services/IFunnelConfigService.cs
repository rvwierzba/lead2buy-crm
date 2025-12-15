using Lead2Buy.API.Models;
using System;

namespace Lead2Buy.API.Services
{
    public interface IFunnelConfigService
    {
        Task<List<FunnelStage>> GetStagesAsync();

        // ✅ Corrigido: order agora é int
        Task<FunnelStage> CreateStageAsync(string name, int order, bool isFinal = false);

        Task AssignResponsibleAsync(Guid stageId, Guid userId);
        
        Task<User?> GetResponsibleForStageAsync(Guid stageId);
    }
}
