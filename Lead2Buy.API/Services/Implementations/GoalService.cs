using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Goals;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Lead2Buy.API.Data;

namespace Lead2Buy.API.Services.Implementations
{
    public class GoalService : IGoalService
    {
        private readonly AppDbContext _context;
        private readonly IGoalAuditService _audit;

        // TODO: Substituir isso pelo seu serviço real de usuário logado
        private Guid ActorId => Guid.Parse("00000000-0000-0000-0000-000000000001");

        public GoalService(AppDbContext context, IGoalAuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        // ============================================================
        // GET — META INDIVIDUAL POR USUÁRIO + PERÍODO
        // ============================================================
        public async Task<Goal?> GetUserGoalAsync(Guid userId, string period)
        {
            return await _context.Goals
                .FirstOrDefaultAsync(g =>
                    g.UserId == userId &&
                    g.Period == period &&
                    g.Type == GoalType.Individual);
        }

        // ============================================================
        // GET — META DO TIME POR PERÍODO
        // ============================================================
        public async Task<Goal?> GetTeamGoalAsync(string period)
        {
            return await _context.Goals
                .FirstOrDefaultAsync(g =>
                    g.UserId == null &&
                    g.Period == period &&
                    g.Type == GoalType.Team);
        }

        // ============================================================
        // LISTAR METAS INDIVIDUAIS (opcionalmente por período)
        // ============================================================
        public async Task<IEnumerable<Goal>> ListUserGoalsAsync(string? period)
        {
            var query = _context.Goals
                .Where(g => g.Type == GoalType.Individual)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(period))
                query = query.Where(g => g.Period == period);

            return await query
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync();
        }

        // ============================================================
        // LISTAR METAS DO TIME (opcionalmente por período)
        // ============================================================
        public async Task<IEnumerable<Goal>> ListTeamGoalsAsync(string? period)
        {
            var query = _context.Goals
                .Where(g => g.Type == GoalType.Team)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(period))
                query = query.Where(g => g.Period == period);

            return await query
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync();
        }

        // ============================================================
        // GET — META POR ID
        // ============================================================
        public async Task<Goal?> GetGoalByIdAsync(Guid id)
        {
            return await _context.Goals
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        // ============================================================
        // POST — CRIAR OU ATUALIZAR META
        // ============================================================
        public async Task<Goal> SaveGoalAsync(GoalDto dto)
        {
            var goal = await _context.Goals
                .FirstOrDefaultAsync(g =>
                    g.UserId == dto.UserId &&
                    g.Period == dto.Period &&
                    g.Type == dto.Type);

            var before = goal?.Clone();

            bool isCreate = goal == null;

            if (goal == null)
            {
                goal = new Goal
                {
                    UserId = dto.UserId,
                    Type = dto.Type,
                    Period = dto.Period,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Goals.Add(goal);
            }

            goal.Leads = dto.Leads;
            goal.Opportunities = dto.Opportunities;
            goal.Converted = dto.Converted;
            goal.Revenue = dto.Revenue;
            goal.ConversionRate = dto.ConversionRate;
            goal.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // AUDITORIA
            await _audit.LogAsync(new GoalAuditDto
            {
                GoalId = goal.Id,
                UserId = goal.UserId,
                ActorId = ActorId,
                Action = isCreate ? "create" : "update",
                Type = goal.Type.ToString(),
                Period = goal.Period,
                Before = before,
                After = goal
            });

            return goal;
        }

        // ============================================================
        // PUT — ATUALIZAR META POR ID
        // ============================================================
        public async Task<Goal?> UpdateGoalAsync(Guid id, GoalDto dto)
        {
            var goal = await _context.Goals.FirstOrDefaultAsync(g => g.Id == id);

            if (goal == null)
                return null;

            var before = goal.Clone();

            goal.UserId = dto.UserId;
            goal.Type = dto.Type;
            goal.Period = dto.Period;
            goal.Leads = dto.Leads;
            goal.Opportunities = dto.Opportunities;
            goal.Converted = dto.Converted;
            goal.Revenue = dto.Revenue;
            goal.ConversionRate = dto.ConversionRate;
            goal.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // AUDITORIA
            await _audit.LogAsync(new GoalAuditDto
            {
                GoalId = goal.Id,
                UserId = goal.UserId,
                ActorId = ActorId,
                Action = "update",
                Type = goal.Type.ToString(),
                Period = goal.Period,
                Before = before,
                After = goal
            });

            return goal;
        }

        // ============================================================
        // DELETE — EXCLUIR META POR ID
        // ============================================================
        public async Task<bool> DeleteGoalAsync(Guid id)
        {
            var goal = await _context.Goals.FirstOrDefaultAsync(g => g.Id == id);

            if (goal == null)
                return false;

            var before = goal.Clone();

            _context.Goals.Remove(goal);
            await _context.SaveChangesAsync();

            // AUDITORIA
            await _audit.LogAsync(new GoalAuditDto
            {
                GoalId = goal.Id,
                UserId = goal.UserId,
                ActorId = ActorId,
                Action = "delete",
                Type = goal.Type.ToString(),
                Period = goal.Period,
                Before = before,
                After = null
            });

            return true;
        }
    }
}
