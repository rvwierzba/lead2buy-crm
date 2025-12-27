using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Sources;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Lead2Buy.API.Services.Implementations
{
    public class SourceService : ISourceService
    {
        private readonly AppDbContext _db;

        public SourceService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<LeadSourceDto>> GetAllAsync(bool includeInactive = false)
        {
            var query = _db.LeadSources.AsQueryable();

            if (!includeInactive)
                query = query.Where(s => s.IsActive);

            var list = await query
                .OrderBy(s => s.Name)
                .ToListAsync();

            return list.Select(s => new LeadSourceDto
            {
                Id = s.Id,
                Name = s.Name,
                IsActive = s.IsActive
            }).ToList();
        }

        public async Task<LeadSourceDto?> GetByIdAsync(Guid id)
        {
            var source = await _db.LeadSources.FirstOrDefaultAsync(s => s.Id == id);
            if (source == null) return null;

            return new LeadSourceDto
            {
                Id = source.Id,
                Name = source.Name,
                IsActive = source.IsActive
            };
        }

        public async Task<LeadSourceDto> CreateAsync(LeadSourceCreateDto dto)
        {
            if (await _db.LeadSources.AnyAsync(s => s.Name.ToLower() == dto.Name.ToLower()))
                throw new Exception("Já existe uma origem com esse nome.");

            var source = new LeadSource
            {
                Name = dto.Name,
                IsActive = true
            };

            _db.LeadSources.Add(source);
            await _db.SaveChangesAsync();

            return new LeadSourceDto
            {
                Id = source.Id,
                Name = source.Name,
                IsActive = source.IsActive
            };
        }

        public async Task<LeadSourceDto> UpdateAsync(Guid id, LeadSourceUpdateDto dto)
        {
            var source = await _db.LeadSources.FirstOrDefaultAsync(s => s.Id == id);
            if (source == null)
                throw new Exception("Origem não encontrada.");

            source.Name = dto.Name;
            source.IsActive = dto.IsActive;

            await _db.SaveChangesAsync();

            return new LeadSourceDto
            {
                Id = source.Id,
                Name = source.Name,
                IsActive = source.IsActive
            };
        }

        public async Task DeleteAsync(Guid id)
        {
            var source = await _db.LeadSources.FirstOrDefaultAsync(s => s.Id == id);
            if (source == null)
                throw new Exception("Origem não encontrada.");

            _db.LeadSources.Remove(source);
            await _db.SaveChangesAsync();
        }
    }
}
