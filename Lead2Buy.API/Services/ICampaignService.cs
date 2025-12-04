using Lead2Buy.API.DTOs.Campaign;

namespace Lead2Buy.API.Services
{
    public interface ICampaignService
    {
        Task<List<CampaignDto>> GetAllAsync();
        Task<CampaignDto?> GetByIdAsync(Guid id);
        Task<CampaignDto> CreateAsync(CreateCampaignDto dto);
        Task<CampaignDto?> UpdateAsync(Guid id, UpdateCampaignDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
