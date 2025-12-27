using System;
using Lead2Buy.API.DTOs.Opportunities;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IOpportunityService
    {
        Task<OpportunityDetailDto> CreateAsync(OpportunityCreateDto dto);
        Task<OpportunityDetailDto> UpdateAsync(Guid id, OpportunityUpdateDto dto);
        Task DeleteAsync(Guid id);

        Task<OpportunityDetailDto?> GetByIdAsync(Guid id);
        Task<OpportunityDetailDto?> GetByLeadIdAsync(Guid leadId);
    }
}
