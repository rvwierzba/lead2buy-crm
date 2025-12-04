using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Campaign;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services
{
    public class CampaignService : ICampaignService
    {
        private readonly AppDbContext _db;

        public CampaignService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<CampaignDto>> GetAllAsync()
        {
            return await _db.Campaigns
                .Select(c => new CampaignDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Source = c.Source,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate
                })
                .ToListAsync();
        }

        public async Task<CampaignDto?> GetByIdAsync(Guid id)
        {
            var campaign = await _db.Campaigns.FindAsync(id);
            if (campaign == null) return null;

            return new CampaignDto
            {
                Id = campaign.Id,
                Name = campaign.Name,
                Source = campaign.Source,
                StartDate = campaign.StartDate,
                EndDate = campaign.EndDate
            };
        }

        public async Task<CampaignDto> CreateAsync(CreateCampaignDto dto)
        {
            var start = dto.StartDate.HasValue ? dto.StartDate.Value : DateTime.UtcNow;
            var end   = dto.EndDate.HasValue   ? dto.EndDate.Value   : DateTime.UtcNow;

            var campaign = new Campaign
            {
                Id = Guid.NewGuid(),
                Name = dto.Name ?? string.Empty,
                Source = dto.Source ?? string.Empty,
                StartDate = start,
                EndDate = end
            };

            _db.Campaigns.Add(campaign);
            await _db.SaveChangesAsync();

            return new CampaignDto
            {
                Id = campaign.Id,
                Name = campaign.Name,
                Source = campaign.Source,
                StartDate = campaign.StartDate,
                EndDate = campaign.EndDate
            };
        }

        public async Task<CampaignDto?> UpdateAsync(Guid id, UpdateCampaignDto dto)
        {
            var campaign = await _db.Campaigns.FindAsync(id);
            if (campaign == null) return null;

            campaign.Name = dto.Name ?? string.Empty;
            campaign.Source = dto.Source ?? string.Empty;

            var start = dto.StartDate.HasValue ? dto.StartDate.Value : DateTime.UtcNow;
            var end   = dto.EndDate.HasValue   ? dto.EndDate.Value   : DateTime.UtcNow;

            campaign.StartDate = start;
            campaign.EndDate   = end;

            await _db.SaveChangesAsync();

            return new CampaignDto
            {
                Id = campaign.Id,
                Name = campaign.Name,
                Source = campaign.Source,
                StartDate = campaign.StartDate,
                EndDate = campaign.EndDate
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var campaign = await _db.Campaigns.FindAsync(id);
            if (campaign == null) return false;

            _db.Campaigns.Remove(campaign);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
