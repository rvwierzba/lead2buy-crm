using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.N8N;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;
using System;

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

        var lead = new Lead
        {
            Id = Guid.NewGuid(),
            Name = req.Name?.Trim() ?? string.Empty,
            Phone = req.Phone?.Trim(),
            Email = null,
            Source = req.Source,
            CreatedAt = DateTime.UtcNow
        };

        _db.Leads.Add(lead);

        _db.UserActivities.Add(new UserActivity
        {
            UserId = Guid.Empty,
            LeadId = lead.Id,
            OccurredAt = DateTime.UtcNow,
            ActionType = "LeadImported",
            Details = $"Imported from {req.Source} (Interest: {req.Interest})"
        });

        await _db.SaveChangesAsync();
        return lead.Id;
    }
}
