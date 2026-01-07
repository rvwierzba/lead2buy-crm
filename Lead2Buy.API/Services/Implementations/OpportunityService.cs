using System;
using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Opportunities;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services.Implementations
{
    public class OpportunityService : IOpportunityService
    {
        private readonly AppDbContext _db;

        public OpportunityService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<OpportunityDetailDto> CreateAsync(OpportunityCreateDto dto)
        {
            var lead = await _db.Leads.FirstOrDefaultAsync(l => l.Id == dto.LeadId);
            if (lead == null)
                throw new Exception("Lead não encontrado.");

            // ✅ Atualiza o status do Lead automaticamente
            lead.Status = LeadStatus.Oportunidade;

            var opportunity = new Opportunity
            {
                LeadId = dto.LeadId,
                ProposalDate = dto.ProposalDate,
                TicketValue = dto.TicketValue,
                Notes = dto.Notes
            };

            _db.Opportunities.Add(opportunity);
            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(opportunity.Id);
        }

        public async Task<OpportunityDetailDto> UpdateAsync(Guid id, OpportunityUpdateDto dto)
        {
            var opp = await _db.Opportunities
                .Include(o => o.Lead)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (opp == null)
                throw new Exception("Oportunidade não encontrada.");

            opp.ProposalDate = dto.ProposalDate;
            opp.TicketValue = dto.TicketValue;
            opp.Notes = dto.Notes;

            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(opp.Id);
        }

        public async Task DeleteAsync(Guid id)
        {
            var opp = await _db.Opportunities.FirstOrDefaultAsync(o => o.Id == id);
            if (opp == null)
                throw new Exception("Oportunidade não encontrada.");

            _db.Opportunities.Remove(opp);
            await _db.SaveChangesAsync();
        }

        public async Task<OpportunityDetailDto?> GetByIdAsync(Guid id)
        {
            return await MapToDetailDtoAsync(id);
        }

        public async Task<OpportunityDetailDto?> GetByLeadIdAsync(Guid leadId)
        {
            var opp = await _db.Opportunities.FirstOrDefaultAsync(o => o.LeadId == leadId);
            if (opp == null) return null;

            return await MapToDetailDtoAsync(opp.Id);
        }

        private async Task<OpportunityDetailDto?> MapToDetailDtoAsync(Guid id)
        {
            var opp = await _db.Opportunities
                .Include(o => o.Lead)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (opp == null) return null;

            return new OpportunityDetailDto
            {
                Id = opp.Id,
                LeadId = opp.LeadId,
                LeadName = opp.Lead.Name,
                LeadPhone = opp.Lead.Phone,
                LeadEmail = opp.Lead.Email,
                ProposalDate = opp.ProposalDate,
                TicketValue = opp.TicketValue,
                Notes = opp.Notes
            };
        }
    }
}
