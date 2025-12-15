using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.N8N;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services;

public class IntegrationsService : IIntegrationsService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public IntegrationsService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<Guid?> ReceiveLeadAsync(N8nLeadRequestDto req, string? apiKeyHeader)
    {
        var validKey = _config["N8n:ApiKey"];
        if (string.IsNullOrWhiteSpace(validKey) || apiKeyHeader != validKey)
            return null;

        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            Name = req.Name.Trim(),
            Phone = req.Phone?.Trim(),
            Email = null,
            CreatedAt = DateTime.UtcNow,
            UserId = Guid.Empty // sem usuário responsável ainda
        };

        _db.Contacts.Add(contact);

        _db.UserActivities.Add(new UserActivity
        {
            UserId = Guid.Empty,
            ContactId = contact.Id,
            OccurredAt = DateTime.UtcNow,
            ActionType = "LeadImported",
            Details = $"Imported from {req.Source} (Interest: {req.Interest})"
        });

        await _db.SaveChangesAsync();
        return contact.Id;
    }
}
