using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.Enums;


namespace Lead2Buy.API.Services.Interfaces
{
    public interface ILeadService
    {
        Task<LeadDetailDto> CreateAsync(LeadCreateDto dto);
        Task<LeadDetailDto> UpdateAsync(Guid id, LeadUpdateDto dto);
        Task DeleteAsync(Guid id);

        Task<LeadDetailDto?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<LeadListItemDto>> GetAllAsync(
            LeadStatus? status = null,
            Guid? responsibleId = null,
            Guid? sourceId = null,
            string? search = null);
    }
}
