using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Contact;
using Lead2Buy.API.DTOs.Timeline;
using Lead2Buy.API.DTOs.Interaction;
using Lead2Buy.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Lead2Buy.API.Hubs;

namespace Lead2Buy.API.Services
{
    public class ContactsService : IContactsService
    {
        private readonly AppDbContext _db;
        private readonly IHubContext<NotificationHub>? _hub;

        public ContactsService(AppDbContext db, IHubContext<NotificationHub>? hub = null)
        {
            _db = db;
            _hub = hub;
        }

        public async Task<List<Contact>> GetContactsAsync(string? search, Guid? stageId)
        {
            var query = _db.Contacts
                .Include(c => c.FunnelStage)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.ToLowerInvariant();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    (!string.IsNullOrEmpty(c.PhoneNumber) && c.PhoneNumber.Contains(term)) ||
                    (!string.IsNullOrEmpty(c.Email) && c.Email.ToLower().Contains(term))
                );
            }

            if (stageId.HasValue)
                query = query.Where(c => c.FunnelStageId == stageId.Value);

            return await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        public async Task<Contact?> GetContactByIdAsync(Guid id)
        {
            return await _db.Contacts
                .Include(c => c.Interactions)
                .Include(c => c.FunnelStage)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // ✅ CRIAÇÃO DE CONTATO — AGORA 100% CORRETA
        public async Task<Contact> CreateContactAsync(CreateContactDto request)
        {
            var newContact = new Contact
            {
                Name = request.Name,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                Source = request.Source,
                Gender = request.Gender,
                DateOfBirth = request.DateOfBirth.HasValue
                    ? DateTime.SpecifyKind(request.DateOfBirth.Value, DateTimeKind.Utc)
                    : null,
                Cep = request.Cep,
                Street = request.Street,
                Number = request.Number,
                Neighborhood = request.Neighborhood,
                City = request.City,
                State = request.State,
                Observations = request.Observations,

                // ✅ Agora vem do controller (nunca Guid.Empty)
                FunnelStageId = request.FunnelStageId!.Value,

                // ✅ Agora o responsável é salvo corretamente
                ResponsibleUserId = request.ResponsibleUserId,

                CreatedAt = DateTime.UtcNow
            };

            _db.Contacts.Add(newContact);
            await _db.SaveChangesAsync();

            if (_hub is not null)
                await _hub.Clients.All.SendAsync("ReceiveNotification", $"Novo lead adicionado: {newContact.Name}");

            return newContact;
        }

        public async Task<Contact?> UpdateContactAsync(Guid id, UpdateContactDto request)
        {
            var contact = await _db.Contacts.FindAsync(id);
            if (contact is null) return null;

            contact.Name = request.Name;
            contact.PhoneNumber = request.PhoneNumber;
            contact.Email = request.Email;
            contact.Source = request.Source;
            contact.Gender = request.Gender;
            contact.DateOfBirth = request.DateOfBirth.HasValue
                ? DateTime.SpecifyKind(request.DateOfBirth.Value, DateTimeKind.Utc)
                : null;
            contact.Cep = request.Cep;
            contact.Street = request.Street;
            contact.Number = request.Number;
            contact.Neighborhood = request.Neighborhood;
            contact.City = request.City;
            contact.State = request.State;
            contact.Observations = request.Observations;

            if (request.FunnelStageId.HasValue)
                contact.FunnelStageId = request.FunnelStageId.Value;

            await _db.SaveChangesAsync();
            return contact;
        }

        public async Task<bool> DeleteContactAsync(Guid id)
        {
            var contact = await _db.Contacts.FindAsync(id);
            if (contact is null) return false;

            _db.Contacts.Remove(contact);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<Interaction?> AddInteractionAsync(Guid contactId, CreateInteractionDto request)
        {
            var contact = await _db.Contacts.FindAsync(contactId);
            if (contact is null) return null;

            var newInteraction = new Interaction
            {
                Type = request.Type,
                Notes = request.Notes,
                ContactId = contactId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Interactions.Add(newInteraction);
            await _db.SaveChangesAsync();
            return newInteraction;
        }

        public async Task<byte[]> ExportContactsCsvAsync()
        {
            var contacts = await _db.Contacts
                .Include(c => c.FunnelStage)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var export = contacts.Select(c => new
            {
                c.Name,
                c.PhoneNumber,
                c.Email,
                c.Source,
                c.Gender,
                DateOfBirth = c.DateOfBirth?.ToString("yyyy-MM-dd"),
                c.Cep,
                c.Street,
                c.Number,
                c.Neighborhood,
                c.City,
                c.State,
                c.Observations,
                FunnelStage = c.FunnelStage?.Name ?? ""
            }).ToList();

            using var memoryStream = new MemoryStream();
            using var writer = new StreamWriter(memoryStream, System.Text.Encoding.UTF8);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            await csv.WriteRecordsAsync(export);
            await writer.FlushAsync();
            return memoryStream.ToArray();
        }

        public async Task<(int importedCount, List<string> errors)> ImportContactsCsvAsync(IFormFile file)
        {
            var newContacts = new List<Contact>();
            var validationErrors = new List<string>();
            var rowNumber = 1;

            if (file is null || file.Length == 0)
            {
                validationErrors.Add("Nenhum arquivo enviado.");
                return (0, validationErrors);
            }

            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    PrepareHeaderForMatch = args => args.Header.Replace("*", "").Trim(),
                    MissingFieldFound = null,
                    HeaderValidated = null
                };

                using var reader = new StreamReader(file.OpenReadStream());
                using var csv = new CsvReader(reader, config);

                csv.Context.RegisterClassMap<ContactImportDtoMap>();
                var records = csv.GetRecords<ContactImportDto>().ToList();

                foreach (var record in records)
                {
                    rowNumber++;

                    if (record.Name?.Trim() == "Ex: Ana Silva")
                        continue;

                    if (string.IsNullOrWhiteSpace(record.Name) || string.IsNullOrWhiteSpace(record.PhoneNumber))
                    {
                        validationErrors.Add($"Linha {rowNumber}: Nome e Telefone são obrigatórios.");
                        continue;
                    }

                    FunnelStage? stage = null;
                    if (!string.IsNullOrWhiteSpace(record.Status))
                        stage = await _db.FunnelStages.FirstOrDefaultAsync(s => s.Name == record.Status);
                    if (stage is null)
                        stage = await _db.FunnelStages.FirstOrDefaultAsync(s => s.Name == "Lead");

                    var contact = new Contact
                    {
                        Name = record.Name,
                        PhoneNumber = record.PhoneNumber,
                        Email = record.Email,
                        Source = record.Source,
                        Gender = record.Gender,
                        DateOfBirth = record.DateOfBirth.HasValue
                            ? DateTime.SpecifyKind(record.DateOfBirth.Value, DateTimeKind.Utc)
                            : null,
                        Cep = record.Cep,
                        Street = record.Street,
                        Number = record.Number,
                        Neighborhood = record.Neighborhood,
                        City = record.City,
                        State = record.State,
                        Observations = record.Observations,
                        FunnelStageId = stage?.Id ?? Guid.Empty,
                        CreatedAt = DateTime.UtcNow
                    };

                    newContacts.Add(contact);
                }

                if (validationErrors.Any())
                    return (0, validationErrors);

                await _db.Contacts.AddRangeAsync(newContacts);
                await _db.SaveChangesAsync();

                return (newContacts.Count, validationErrors);
            }
            catch
            {
                validationErrors.Add("Erro interno ao processar o arquivo. Verifique o formato do CSV.");
                return (0, validationErrors);
            }
        }

        public async Task<List<TimelineItemDto>> GetTimelineAsync(Guid contactId)
        {
            var interactions = await _db.Interactions
                .Where(i => i.ContactId == contactId)
                .Select(i => new TimelineItemDto
                {
                    Kind = "interaction",
                    When = i.CreatedAt,
                    Title = i.Type,
                    Details = i.Notes
                })
                .ToListAsync();

            var tasks = await _db.CrmTasks
                .Where(t => t.ContactId == contactId)
                .Select(t => new TimelineItemDto
                {
                    Kind = "task",
                    When = t.DueDate,
                    Title = t.Title,
                    Details = t.Description
                })
                .ToListAsync();

            var activities = await _db.UserActivities
                .Where(a => a.ContactId == contactId)
                .Select(a => new TimelineItemDto
                {
                    Kind = "activity",
                    When = a.OccurredAt,
                    Title = a.ActionType,
                    Details = a.Details
                })
                .ToListAsync();

            return interactions
                .Concat(tasks)
                .Concat(activities)
                .OrderByDescending(x => x.When)
                .ToList();
        }
    }
}
