// Services/IContactsService.cs
using Lead2Buy.API.Dtos.Contact;
using Lead2Buy.API.DTOs.Timeline;
using Lead2Buy.API.Models;
using Microsoft.AspNetCore.Http;

namespace Lead2Buy.API.Services;

public interface IContactsService
{
    Task<List<Contact>> GetContactsAsync(string? search, Guid? stageId);
    Task<Contact?> GetContactByIdAsync(Guid id);
    Task<Contact> CreateContactAsync(CreateContactDto request);
    Task<Contact?> UpdateContactAsync(Guid id, UpdateContactDto request);
    Task<bool> DeleteContactAsync(Guid id);

    Task<Interaction?> AddInteractionAsync(Guid contactId, Lead2Buy.API.Dtos.Interaction.CreateInteractionDto request);

    Task<byte[]> ExportContactsCsvAsync();
    Task<(int importedCount, List<string> errors)> ImportContactsCsvAsync(IFormFile file);

    Task<List<TimelineItemDto>> GetTimelineAsync(Guid contactId);
}
