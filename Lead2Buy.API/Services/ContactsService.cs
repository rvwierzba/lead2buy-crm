using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Contact;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Lead2Buy.API.Services
{
    public class ContactsService : IContactsService
    {
        private readonly AppDbContext _context;

        public ContactsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ContactDto>> GetContactsAsync(string? search = null)
        {
            var query = _context.Contacts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    (c.Email != null && c.Email.ToLower().Contains(term)) ||
                    (c.Phone != null && c.Phone.ToLower().Contains(term)));
            }

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ContactDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.Phone,
                    Email = c.Email,
                    Facebook = c.Facebook,
                    Instagram = c.Instagram,
                    Whatsapp = c.Whatsapp,
                    X = c.X,
                    Youtube = c.Youtube,
                    Description = c.Description,
                    CreatedAt = c.CreatedAt,
                    UserId = c.UserId
                })
                .ToListAsync();
        }

        public async Task<ContactDto?> GetContactByIdAsync(Guid id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
                return null;

            return new ContactDto
            {
                Id = contact.Id,
                Name = contact.Name,
                Phone = contact.Phone,
                Email = contact.Email,
                Facebook = contact.Facebook,
                Instagram = contact.Instagram,
                Whatsapp = contact.Whatsapp,
                X = contact.X,
                Youtube = contact.Youtube,
                Description = contact.Description,
                CreatedAt = contact.CreatedAt,
                UserId = contact.UserId
            };
        }

        public async Task<ContactDto> CreateContactAsync(ContactCreateDto dto)
        {
            var contact = new Contact
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                Facebook = dto.Facebook,
                Instagram = dto.Instagram,
                Whatsapp = dto.Whatsapp,
                X = dto.X,
                Youtube = dto.Youtube,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                UserId = dto.UserId
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return new ContactDto
            {
                Id = contact.Id,
                Name = contact.Name,
                Phone = contact.Phone,
                Email = contact.Email,
                Facebook = contact.Facebook,
                Instagram = contact.Instagram,
                Whatsapp = contact.Whatsapp,
                X = contact.X,
                Youtube = contact.Youtube,
                Description = contact.Description,
                CreatedAt = contact.CreatedAt,
                UserId = contact.UserId
            };
        }

        public async Task<ContactDto?> UpdateContactAsync(Guid id, ContactUpdateDto dto)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
                return null;

            contact.Name = dto.Name;
            contact.Phone = dto.Phone;
            contact.Email = dto.Email;
            contact.Facebook = dto.Facebook;
            contact.Instagram = dto.Instagram;
            contact.Whatsapp = dto.Whatsapp;
            contact.X = dto.X;
            contact.Youtube = dto.Youtube;
            contact.Description = dto.Description;

            await _context.SaveChangesAsync();

            return new ContactDto
            {
                Id = contact.Id,
                Name = contact.Name,
                Phone = contact.Phone,
                Email = contact.Email,
                Facebook = contact.Facebook,
                Instagram = contact.Instagram,
                Whatsapp = contact.Whatsapp,
                X = contact.X,
                Youtube = contact.Youtube,
                Description = contact.Description,
                CreatedAt = contact.CreatedAt,
                UserId = contact.UserId
            };
        }

        public async Task<bool> DeleteContactAsync(Guid id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
                return false;

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
