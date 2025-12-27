using Lead2Buy.API.DTOs.Goals;
using Lead2Buy.API.Domain;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lead2Buy.API.Data;

namespace Lead2Buy.API.Services.Implementations
{
    public class GoalAuditService : IGoalAuditService
    {
        private readonly AppDbContext _db;

        public GoalAuditService(AppDbContext db)
        {
            _db = db;
        }

        public async Task LogAsync(GoalAuditDto dto)
        {
            var entity = new GoalAudit
            {
                GoalId = dto.GoalId,
                UserId = dto.UserId,
                ActorId = dto.ActorId,
                Action = dto.Action,
                Type = dto.Type,
                Period = dto.Period,
                BeforeJson = dto.Before != null ? JsonConvert.SerializeObject(dto.Before) : null,
                AfterJson = dto.After != null ? JsonConvert.SerializeObject(dto.After) : null,
                CreatedAt = DateTime.UtcNow
            };

            _db.GoalAudits.Add(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<GoalAuditDto>> ListAsync(
            string period,
            Guid? userId,
            string type,
            string action
        )
        {
            var query = _db.GoalAudits.AsQueryable();

            if (!string.IsNullOrWhiteSpace(period))
                query = query.Where(x => x.Period == period);

            if (userId.HasValue)
                query = query.Where(x => x.UserId == userId);

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(x => x.Type == type);

            if (!string.IsNullOrWhiteSpace(action))
                query = query.Where(x => x.Action == action);

            var list = await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return list.Select(x => new GoalAuditDto
            {
                Id = x.Id,
                GoalId = x.GoalId,
                UserId = x.UserId,
                ActorId = x.ActorId,
                Action = x.Action,
                Type = x.Type,
                Period = x.Period,
                CreatedAt = x.CreatedAt,
                Before = x.BeforeJson != null ? JsonConvert.DeserializeObject(x.BeforeJson) : null,
                After = x.AfterJson != null ? JsonConvert.DeserializeObject(x.AfterJson) : null
            });
        }
    }
}
