using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.DTOs.Interaction;
using Lead2Buy.API.DTOs.Timeline;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services
{
    public class LeadsService : ILeadsService
    {
        private readonly AppDbContext _context;

        public LeadsService(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Criar Lead
        public async Task<LeadDto> CreateLeadAsync(LeadCreateDto dto)
        {
            var stage = await _context.FunnelStages
                .FirstOrDefaultAsync(f => f.Id == dto.FunnelStageId);

            if (stage == null)
                throw new InvalidOperationException("Estágio do funil não encontrado.");

            var lead = new Lead
            {
                Id = Guid.NewGuid(),
                Name = dto.Name ?? string.Empty,
                Phone = dto.Phone ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                Source = dto.Source ?? string.Empty,
                Gender = dto.Gender ?? string.Empty,
                DateOfBirth = dto.DateOfBirth,
                Cep = dto.Cep ?? string.Empty,
                Street = dto.Street ?? string.Empty,
                Number = dto.Number ?? string.Empty,
                Neighborhood = dto.Neighborhood ?? string.Empty,
                City = dto.City ?? string.Empty,
                State = dto.State ?? string.Empty,
                Interest = dto.Interest ?? string.Empty,
                Observations = dto.Observations ?? string.Empty,
                FunnelStageId = dto.FunnelStageId,
                ResponsibleUserId = dto.ResponsibleUserId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Leads.Add(lead);
            await _context.SaveChangesAsync();

            await _context.Entry(lead).Reference(l => l.FunnelStage).LoadAsync();
            await _context.Entry(lead).Reference(l => l.ResponsibleUser).LoadAsync();

            return MapToDto(lead);
        }

        // ✅ Buscar Leads com filtros
        public async Task<IEnumerable<LeadDto>> GetLeadsAsync(string? search = null, Guid? stageId = null)
        {
            var query = _context.Leads
                .Include(l => l.FunnelStage)
                .Include(l => l.ResponsibleUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(l =>
                    l.Name.Contains(search) ||
                    (l.Email != null && l.Email.Contains(search)) ||
                    (l.Phone != null && l.Phone.Contains(search)));
            }

            if (stageId.HasValue)
                query = query.Where(l => l.FunnelStageId == stageId.Value);

            var leads = await query
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();

            return leads.Select(MapToDto);
        }

        // ✅ Buscar Lead por ID
        public async Task<LeadDto?> GetLeadByIdAsync(Guid id)
        {
            var lead = await _context.Leads
                .Include(l => l.FunnelStage)
                .Include(l => l.ResponsibleUser)
                .FirstOrDefaultAsync(l => l.Id == id);

            return lead == null ? null : MapToDto(lead);
        }

        // ✅ Atualizar Lead
        public async Task<LeadDto?> UpdateLeadAsync(Guid id, LeadUpdateDto dto)
        {
            var lead = await _context.Leads
                .Include(l => l.FunnelStage)
                .Include(l => l.ResponsibleUser)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lead == null)
                return null;

            var stage = await _context.FunnelStages
                .FirstOrDefaultAsync(f => f.Id == dto.FunnelStageId);

            if (stage == null)
                throw new InvalidOperationException("Estágio do funil não encontrado.");

            lead.Name = dto.Name ?? lead.Name;
            lead.Phone = dto.Phone ?? lead.Phone;
            lead.Email = dto.Email ?? lead.Email;
            lead.Source = dto.Source ?? lead.Source;
            lead.Gender = dto.Gender ?? lead.Gender;
            lead.DateOfBirth = dto.DateOfBirth;
            lead.Cep = dto.Cep ?? lead.Cep;
            lead.Street = dto.Street ?? lead.Street;
            lead.Number = dto.Number ?? lead.Number;
            lead.Neighborhood = dto.Neighborhood ?? lead.Neighborhood;
            lead.City = dto.City ?? lead.City;
            lead.State = dto.State ?? lead.State;
            lead.Interest = dto.Interest ?? lead.Interest;
            lead.Observations = dto.Observations ?? lead.Observations;
            lead.FunnelStageId = dto.FunnelStageId;
            lead.ResponsibleUserId = dto.ResponsibleUserId;

            await _context.SaveChangesAsync();

            await _context.Entry(lead).Reference(l => l.FunnelStage).LoadAsync();
            await _context.Entry(lead).Reference(l => l.ResponsibleUser).LoadAsync();

            return MapToDto(lead);
        }

        // ✅ Deletar Lead
        public async Task<bool> DeleteLeadAsync(Guid id)
        {
            var lead = await _context.Leads.FindAsync(id);
            if (lead == null)
                return false;

            _context.Leads.Remove(lead);
            await _context.SaveChangesAsync();
            return true;
        }

        // ✅ Adicionar interação
        public async Task<InteractionDto?> AddInteractionAsync(Guid leadId, CreateInteractionDto dto)
        {
            var lead = await _context.Leads.FindAsync(leadId);
            if (lead == null)
                return null;

            var interaction = new Interaction
            {
                Id = Guid.NewGuid(),
                LeadId = leadId,
                Type = dto.Type,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.Interactions.Add(interaction);
            await _context.SaveChangesAsync();

            return new InteractionDto
            {
                Id = interaction.Id,
                Type = interaction.Type,
                Notes = interaction.Notes,
                CreatedAt = interaction.CreatedAt
            };
        }

        // ✅ Timeline
        public async Task<IEnumerable<TimelineItemDto>> GetTimelineAsync(Guid leadId)
        {
            var interactions = await _context.Interactions
                .Where(i => i.LeadId == leadId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            return interactions.Select(i => new TimelineItemDto
            {
                Id = i.Id,
                Type = i.Type,
                Notes = i.Notes,
                CreatedAt = i.CreatedAt
            });
        }

        // ✅ Converter Lead em Contact
        public async Task<Guid?> ConvertToContactAsync(Guid leadId)
        {
            var lead = await _context.Leads.FindAsync(leadId);
            if (lead == null)
                return null;

            var contact = new Contact
            {
                Id = Guid.NewGuid(),
                Name = lead.Name,
                Email = lead.Email,
                Phone = lead.Phone,
                CreatedAt = DateTime.UtcNow
            };

            _context.Contacts.Add(contact);

            _context.Leads.Remove(lead);
            await _context.SaveChangesAsync();

            return contact.Id;
        }

        // ✅ Mapper
        private static LeadDto MapToDto(Lead l)
        {
            return new LeadDto
            {
                Id = l.Id,
                Name = l.Name,
                Phone = l.Phone,
                Email = l.Email,
                Source = l.Source,
                Gender = l.Gender,
                DateOfBirth = l.DateOfBirth,
                Cep = l.Cep,
                Street = l.Street,
                Number = l.Number,
                Neighborhood = l.Neighborhood,
                City = l.City,
                State = l.State,
                Interest = l.Interest,
                Observations = l.Observations,
                FunnelStageId = l.FunnelStageId,
                FunnelStageName = l.FunnelStage?.Name,
                ResponsibleUserId = l.ResponsibleUserId,
                ResponsibleUserName = l.ResponsibleUser?.Name,
                CreatedAt = l.CreatedAt
            };
        }

        // ✅ Mover Lead de estágio
        public async Task<bool> MoveToStageAsync(Guid leadId, Guid newStageId)
        {
            var lead = await _context.Leads.FindAsync(leadId);
            if (lead == null)
                return false;

            var stage = await _context.FunnelStages.FindAsync(newStageId);
            if (stage == null)
                return false;

            lead.FunnelStageId = newStageId;

            var responsible = await _context.StageResponsibilities
                .Where(x => x.FunnelStageId == newStageId && x.Active)
                .OrderByDescending(x => x.AssignedAt)
                .Select(x => x.User)
                .FirstOrDefaultAsync();

            lead.ResponsibleUserId = responsible?.Id;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
