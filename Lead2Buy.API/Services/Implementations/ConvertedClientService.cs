using System;
using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.ConvertedClients;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services.Implementations
{
    public class ConvertedClientService : IConvertedClientService
    {
        private readonly AppDbContext _db;

        public ConvertedClientService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ConvertedClientDetailDto> CreateAsync(ConvertedClientCreateDto dto)
        {
            var lead = await _db.Leads.FirstOrDefaultAsync(l => l.Id == dto.LeadId);
            if (lead == null)
                throw new Exception("Lead não encontrado.");

            // ✅ Atualiza o status do Lead automaticamente
            lead.Status = LeadStatus.Converted;

            var client = new ConvertedClient
            {
                LeadId = dto.LeadId,
                ClosedAt = dto.ClosedAt,
                PaidValue = dto.PaidValue,
                TicketValue = dto.TicketValue,
                Notes = dto.Notes
            };

            _db.ConvertedClients.Add(client);
            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(client.Id);
        }

        public async Task<ConvertedClientDetailDto> UpdateAsync(Guid id, ConvertedClientUpdateDto dto)
        {
            var client = await _db.ConvertedClients
                .Include(c => c.Lead)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
                throw new Exception("Cliente convertido não encontrado.");

            client.ClosedAt = dto.ClosedAt;
            client.PaidValue = dto.PaidValue;
            client.TicketValue = dto.TicketValue;
            client.Notes = dto.Notes;

            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(client.Id);
        }

        public async Task DeleteAsync(Guid id)
        {
            var client = await _db.ConvertedClients.FirstOrDefaultAsync(c => c.Id == id);
            if (client == null)
                throw new Exception("Cliente convertido não encontrado.");

            _db.ConvertedClients.Remove(client);
            await _db.SaveChangesAsync();
        }

        public async Task<ConvertedClientDetailDto?> GetByIdAsync(Guid id)
        {
            return await MapToDetailDtoAsync(id);
        }

        public async Task<ConvertedClientDetailDto?> GetByLeadIdAsync(Guid leadId)
        {
            var client = await _db.ConvertedClients.FirstOrDefaultAsync(c => c.LeadId == leadId);
            if (client == null) return null;

            return await MapToDetailDtoAsync(client.Id);
        }

        private async Task<ConvertedClientDetailDto?> MapToDetailDtoAsync(Guid id)
        {
            var c = await _db.ConvertedClients
                .Include(c => c.Lead)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (c == null) return null;

            return new ConvertedClientDetailDto
            {
                Id = c.Id,
                LeadId = c.LeadId,
                LeadName = c.Lead.Name,
                LeadPhone = c.Lead.Phone,
                LeadEmail = c.Lead.Email,
                ClosedAt = c.ClosedAt,
                PaidValue = c.PaidValue,
                TicketValue = c.TicketValue,
                Notes = c.Notes
            };
        }
    }
}
