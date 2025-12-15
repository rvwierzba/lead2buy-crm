using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.DTOs.Interaction;
using Lead2Buy.API.DTOs.Timeline;
using System;

namespace Lead2Buy.API.Services
{
    public interface ILeadsService
    {
        Task<LeadDto> CreateLeadAsync(LeadCreateDto dto);
        Task<IEnumerable<LeadDto>> GetLeadsAsync(string? search = null, Guid? stageId = null);
        Task<LeadDto?> GetLeadByIdAsync(Guid id);
        Task<LeadDto?> UpdateLeadAsync(Guid id, LeadUpdateDto dto);
        Task<bool> DeleteLeadAsync(Guid id);

        Task<InteractionDto?> AddInteractionAsync(Guid leadId, CreateInteractionDto dto);

        Task<IEnumerable<TimelineItemDto>> GetTimelineAsync(Guid leadId);

        Task<bool> MoveToStageAsync(Guid leadId, Guid newStageId);

        Task<Guid?> ConvertToContactAsync(Guid leadId);
    }
}
