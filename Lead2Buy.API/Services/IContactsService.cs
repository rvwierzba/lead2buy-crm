using Lead2Buy.API.DTOs.Contact;
using System;

namespace Lead2Buy.API.Services
{
    public interface IContactsService
    {
        Task<IEnumerable<ContactDto>> GetContactsAsync(string? search = null);
        Task<ContactDto?> GetContactByIdAsync(Guid id);
        Task<ContactDto> CreateContactAsync(ContactCreateDto dto);
        Task<ContactDto?> UpdateContactAsync(Guid id, ContactUpdateDto dto);
        Task<bool> DeleteContactAsync(Guid id);
    }
}
