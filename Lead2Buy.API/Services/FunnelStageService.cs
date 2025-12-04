using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Funnel;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;
using System; // necessário para Guid

namespace Lead2Buy.API.Services
{
    public class FunnelStageService : IFunnelStageService
    {
        private readonly AppDbContext _db;

        public FunnelStageService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<FunnelStageDto>> GetAllAsync()
        {
            return await _db.FunnelStages
                .OrderBy(fs => fs.Order)
                .Select(fs => new FunnelStageDto
                {
                    Id = fs.Id,   // Guid
                    Name = fs.Name,
                    Order = fs.Order
                })
                .ToListAsync();
        }

        public async Task<FunnelStageDto?> GetByIdAsync(Guid id)
        {
            var stage = await _db.FunnelStages.FindAsync(id);
            if (stage == null) return null;

            return new FunnelStageDto
            {
                Id = stage.Id,
                Name = stage.Name,
                Order = stage.Order
            };
        }

        public async Task<FunnelStageDto> CreateAsync(CreateFunnelStageDto dto)
        {
            var stage = new FunnelStage
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Order = dto.Order
            };

            _db.FunnelStages.Add(stage);
            await _db.SaveChangesAsync();

            return new FunnelStageDto
            {
                Id = stage.Id,
                Name = stage.Name,
                Order = stage.Order
            };
        }

        public async Task<FunnelStageDto?> UpdateAsync(Guid id, UpdateFunnelStageDto dto)
        {
            var stage = await _db.FunnelStages.FindAsync(id);
            if (stage == null) return null;

            stage.Name = dto.Name;
            stage.Order = dto.Order;

            await _db.SaveChangesAsync();

            return new FunnelStageDto
            {
                Id = stage.Id,
                Name = stage.Name,
                Order = stage.Order
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var stage = await _db.FunnelStages.FindAsync(id);
            if (stage == null) return false;

            _db.FunnelStages.Remove(stage);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
