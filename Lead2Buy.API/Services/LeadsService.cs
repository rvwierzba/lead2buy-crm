// Services/LeadsService.cs
using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Timeline;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services;

public class LeadsService : ILeadsService
{
    private readonly AppDbContext _db;

    public LeadsService(AppDbContext db)
    {
        _db = db;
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
