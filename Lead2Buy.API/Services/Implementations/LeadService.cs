using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services.Implementations
{
    public class LeadService : ILeadService
    {
        private readonly AppDbContext _db;

        public LeadService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<LeadDetailDto> CreateAsync(LeadCreateDto dto)
        {
            var lead = new Lead
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                Company = dto.Company,
                Gender = dto.Gender,
                BirthDate = dto.BirthDate,
                SourceId = dto.SourceId,
                ResponsibleUserId = dto.ResponsibleUserId,
                Status = dto.Status,
                Temperature = dto.Temperature,
                NextActionDate = dto.NextActionDate,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            if (!string.IsNullOrWhiteSpace(dto.Cep) ||
                !string.IsNullOrWhiteSpace(dto.Street) ||
                !string.IsNullOrWhiteSpace(dto.City))
            {
                lead.Address = new Address
                {
                    Cep = dto.Cep,
                    Street = dto.Street,
                    Number = dto.Number,
                    Neighborhood = dto.Neighborhood,
                    City = dto.City,
                    State = dto.State
                };
            }

            _db.Leads.Add(lead);
            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(lead.Id);
        }

        public async Task<LeadDetailDto> UpdateAsync(Guid id, LeadUpdateDto dto)
        {
            var lead = await _db.Leads
                .Include(l => l.Address)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lead == null)
                throw new KeyNotFoundException("Lead não encontrado.");

            if (lead.Status != dto.Status)
            {
                var interaction = new Interaction
                {
                    LeadId = lead.Id,
                    Type = InteractionType.StatusChange,
                    Result = $"Status alterado de {lead.Status} para {dto.Status}",
                    CreatedAt = DateTime.UtcNow
                };
                _db.Interactions.Add(interaction);

                if (dto.Status == LeadStatus.Venda &&
                    !await _db.ConvertedClients.AnyAsync(c => c.LeadId == lead.Id))
                {
                    var convertedClient = new ConvertedClient
                    {
                        LeadId = lead.Id,
                        ClosedAt = DateTime.UtcNow,
                        PaidValue = 0,
                        TicketValue = 0,
                        Notes = "Lead convertido automaticamente pelo pipeline."
                    };
                    _db.ConvertedClients.Add(convertedClient);
                }
            }

            if (!string.IsNullOrWhiteSpace(dto.Name))
                lead.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Phone))
                lead.Phone = dto.Phone;
            lead.Email = dto.Email;
            lead.Company = dto.Company;
            lead.Gender = dto.Gender;
            lead.BirthDate = dto.BirthDate;
            lead.SourceId = dto.SourceId;
            lead.ResponsibleUserId = dto.ResponsibleUserId;
            lead.Status = dto.Status;
            lead.Temperature = dto.Temperature;
            lead.NextActionDate = dto.NextActionDate;
            lead.Notes = dto.Notes;
            lead.UpdatedAt = DateTime.UtcNow;

            if (lead.Address == null &&
                (!string.IsNullOrWhiteSpace(dto.Cep) ||
                 !string.IsNullOrWhiteSpace(dto.Street) ||
                 !string.IsNullOrWhiteSpace(dto.City)))
            {
                lead.Address = new Address
                {
                    LeadId = lead.Id,
                    Cep = dto.Cep,
                    Street = dto.Street,
                    Number = dto.Number,
                    Neighborhood = dto.Neighborhood,
                    City = dto.City,
                    State = dto.State
                };
            }
            else if (lead.Address != null)
            {
                lead.Address.Cep = dto.Cep;
                lead.Address.Street = dto.Street;
                lead.Address.Number = dto.Number;
                lead.Address.Neighborhood = dto.Neighborhood;
                lead.Address.City = dto.City;
                lead.Address.State = dto.State;
            }

            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(lead.Id);
        }

        public async Task DeleteAsync(Guid id)
        {
            var lead = await _db.Leads.FirstOrDefaultAsync(l => l.Id == id);

            if (lead == null)
                throw new Exception("Lead não encontrado.");

            _db.Leads.Remove(lead);
            await _db.SaveChangesAsync();
        }

        public async Task<LeadDetailDto?> GetByIdAsync(Guid id)
        {
            return await MapToDetailDtoAsync(id);
        }

        public async Task<IReadOnlyList<LeadListItemDto>> GetAllAsync(
            LeadStatus? status = null,
            Guid? responsibleId = null,
            Guid? sourceId = null,
            string? search = null)
        {
            var query = _db.Leads
                .Include(l => l.Source)
                .Include(l => l.ResponsibleUser)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(l => l.Status == status.Value);

            if (responsibleId.HasValue)
                query = query.Where(l => l.ResponsibleUserId == responsibleId.Value);

            if (sourceId.HasValue)
                query = query.Where(l => l.SourceId == sourceId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(l =>
                    l.Name.ToLower().Contains(term) ||
                    (l.Company != null && l.Company.ToLower().Contains(term)) ||
                    (l.Phone != null && l.Phone.Contains(term)) ||
                    (l.Email != null && l.Email.ToLower().Contains(term)));
            }

            var results = await query
                .OrderByDescending(l => l.CreatedAt)
                .Select(l => new LeadListItemDto
                {
                    Id = l.Id,
                    Name = l.Name,
                    Company = l.Company,
                    Phone = l.Phone,
                    Email = l.Email,
                    SourceName = l.Source != null ? l.Source.Name : null,
                    ResponsibleName = l.ResponsibleUser != null ? l.ResponsibleUser.FullName : null,
                    Status = l.Status,
                    Temperature = l.Temperature,
                    CreatedAt = l.CreatedAt,
                    NextActionDate = l.NextActionDate
                })
                .ToListAsync();

            return results;
        }

        private async Task<LeadDetailDto?> MapToDetailDtoAsync(Guid id)
        {
            var lead = await _db.Leads
                .Include(l => l.Address)
                .Include(l => l.Source)
                .Include(l => l.ResponsibleUser)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lead == null)
                return null;

            return new LeadDetailDto
            {
                Id = lead.Id,
                Name = lead.Name,
                Company = lead.Company,
                Phone = lead.Phone,
                Email = lead.Email,
                Gender = lead.Gender,
                BirthDate = lead.BirthDate,
                SourceId = lead.SourceId,
                SourceName = lead.Source?.Name, // Use null-conditional for Source
                ResponsibleUserId = lead.ResponsibleUserId,
                ResponsibleName = lead.ResponsibleUser?.FullName, // Use null-conditional for ResponsibleUser
                Status = lead.Status,
                Temperature = lead.Temperature,
                CreatedAt = lead.CreatedAt,
                UpdatedAt = lead.UpdatedAt,
                NextActionDate = lead.NextActionDate,
                Notes = lead.Notes,
                Cep = lead.Address?.Cep,
                Street = lead.Address?.Street,
                Number = lead.Address?.Number,
                Neighborhood = lead.Address?.Neighborhood,
                City = lead.Address?.City,
                State = lead.Address?.State
            };
        }
    }
}
