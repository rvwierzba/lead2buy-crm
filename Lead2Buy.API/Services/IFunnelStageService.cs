using Lead2Buy.API.DTOs.Funnel;
using System;

namespace Lead2Buy.API.Services
{
    public interface IFunnelStageService
    {
        Task<List<FunnelStageDto>> GetAllAsync();

        Task<FunnelStageDto?> GetByIdAsync(Guid id);

        Task<FunnelStageDto> CreateAsync(CreateFunnelStageDto dto);

        Task<FunnelStageDto?> UpdateAsync(Guid id, UpdateFunnelStageDto dto);
        
        Task<bool> DeleteAsync(Guid id);
    }
}
