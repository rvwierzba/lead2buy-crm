using Lead2Buy.API.DTOs.Sources;
using System;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface ISourceService
    {
        Task<IReadOnlyList<LeadSourceDto>> GetAllAsync(bool includeInactive = false);
        Task<LeadSourceDto?> GetByIdAsync(Guid id);
        Task<LeadSourceDto> CreateAsync(LeadSourceCreateDto dto);
        Task<LeadSourceDto> UpdateAsync(Guid id, LeadSourceUpdateDto dto);
        Task DeleteAsync(Guid id);
    }
}
