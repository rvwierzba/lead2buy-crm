// Services/NetworkService.cs
using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Network;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services;

public class NetworkService : INetworkService
{
    private readonly AppDbContext _db;

    public NetworkService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<NetworkContactDto>> GetNetworkContactsAsync(Guid userId)
    {
        return await _db.NetworkContacts
            .Where(nc => nc.UserId == userId)
            .OrderBy(nc => nc.Name)
            .Select(nc => new NetworkContactDto
            {
                Id = nc.Id,
                Name = nc.Name,
                PhoneNumber = nc.PhoneNumber,
                Email = nc.Email,
                LinkedInUrl = nc.LinkedInUrl,
                InstagramUrl = nc.InstagramUrl,
                OtherSocialUrl = nc.OtherSocialUrl,
                Notes = nc.Notes,
                FacebookUrl = nc.FacebookUrl,
                WhatsAppNumber = nc.WhatsAppNumber,
                YouTubeChannelUrl = nc.YouTubeChannelUrl
            })
            .ToListAsync();
    }

    public async Task<NetworkContact> CreateNetworkContactAsync(Guid userId, CreateNetworkContactDto dto)
    {
        var newContact = new NetworkContact
        {
            Name = dto.Name,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            LinkedInUrl = dto.LinkedInUrl,
            InstagramUrl = dto.InstagramUrl,
            OtherSocialUrl = dto.OtherSocialUrl,
            Notes = dto.Notes,
            UserId = userId,
            FacebookUrl = dto.FacebookUrl,
            WhatsAppNumber = dto.WhatsAppNumber,
            YouTubeChannelUrl = dto.YouTubeChannelUrl
        };

        _db.NetworkContacts.Add(newContact);
        await _db.SaveChangesAsync();
        return newContact;
    }

    public async Task<bool> UpdateNetworkContactAsync(Guid userId, Guid id, CreateNetworkContactDto dto)
    {
        var contact = await _db.NetworkContacts.FirstOrDefaultAsync(nc => nc.Id == id && nc.UserId == userId);
        if (contact == null) return false;

        contact.Name = dto.Name;
        contact.PhoneNumber = dto.PhoneNumber;
        contact.Email = dto.Email;
        contact.LinkedInUrl = dto.LinkedInUrl;
        contact.InstagramUrl = dto.InstagramUrl;
        contact.OtherSocialUrl = dto.OtherSocialUrl;
        contact.Notes = dto.Notes;
        contact.FacebookUrl = dto.FacebookUrl;
        contact.WhatsAppNumber = dto.WhatsAppNumber;
        contact.YouTubeChannelUrl = dto.YouTubeChannelUrl;

        _db.NetworkContacts.Update(contact);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteNetworkContactAsync(Guid userId, Guid id)
    {
        var contact = await _db.NetworkContacts.FirstOrDefaultAsync(nc => nc.Id == id && nc.UserId == userId);
        if (contact == null) return false;

        _db.NetworkContacts.Remove(contact);
        await _db.SaveChangesAsync();
        return true;
    }
}
