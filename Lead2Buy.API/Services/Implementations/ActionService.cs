using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Actions;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Lead2Buy.API.Services.Implementations
{
    public class ActionService : IActionService
    {
        private readonly AppDbContext _db;

        public ActionService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ActionDetailDto> CreateAsync(ActionCreateDto dto)
        {
            var leadExists = await _db.Leads.AnyAsync(l => l.Id == dto.LeadId);
            if (!leadExists)
                throw new Exception("Lead não encontrado.");

            var action = new ActionItem
            {
                LeadId = dto.LeadId,
                Type = dto.Type,
                Status = ActionStatus.Pending,
                ScheduledFor = dto.ScheduledFor,
                ResponsibleUserId = dto.ResponsibleUserId,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _db.Actions.Add(action);
            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(action.Id);
        }

        public async Task<ActionDetailDto> UpdateAsync(Guid id, ActionUpdateDto dto)
        {
            var action = await _db.Actions
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (action == null)
                throw new Exception("Ação não encontrada.");

            action.Type = dto.Type;
            action.Status = dto.Status;
            action.ScheduledFor = dto.ScheduledFor;
            action.CompletedAt = dto.CompletedAt;
            action.ResponsibleUserId = dto.ResponsibleUserId;
            action.Notes = dto.Notes;

            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(action.Id);
        }

        public async Task DeleteAsync(Guid id)
        {
            var action = await _db.Actions.FirstOrDefaultAsync(a => a.Id == id);
            if (action == null)
                throw new Exception("Ação não encontrada.");

            _db.Actions.Remove(action);
            await _db.SaveChangesAsync();
        }

        public async Task<ActionDetailDto?> GetByIdAsync(Guid id)
        {
            return await MapToDetailDtoAsync(id);
        }

        public async Task<IReadOnlyList<ActionListItemDto>> GetByLeadAsync(Guid leadId)
        {
            var list = await _db.Actions
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .Where(a => a.LeadId == leadId)
                .OrderByDescending(a => a.ScheduledFor ?? a.CreatedAt)
                .ToListAsync();

            return list.Select(MapToListItem).ToList();
        }

        public async Task<IReadOnlyList<ActionListItemDto>> GetByDateAndResponsibleAsync(
            DateTime date,
            Guid? responsibleId = null,
            ActionStatus? status = null,
            ActionType? type = null)
        {
            var start = date.Date;
            var end = start.AddDays(1);

            var query = _db.Actions
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .AsQueryable();

            query = query.Where(a =>
                a.ScheduledFor != null &&
                a.ScheduledFor >= start &&
                a.ScheduledFor < end);

            if (responsibleId.HasValue)
                query = query.Where(a => a.ResponsibleUserId == responsibleId.Value);

            if (status.HasValue)
                query = query.Where(a => a.Status == status.Value);

            if (type.HasValue)
                query = query.Where(a => a.Type == type.Value);

            var list = await query
                .OrderBy(a => a.ScheduledFor)
                .ToListAsync();

            return list.Select(MapToListItem).ToList();
        }

        private async Task<ActionDetailDto?> MapToDetailDtoAsync(Guid id)
        {
            var action = await _db.Actions
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (action == null)
                return null;

            return new ActionDetailDto
            {
                Id = action.Id,
                LeadId = action.LeadId,
                LeadName = action.Lead.Name,
                LeadPhone = action.Lead.Phone,
                LeadEmail = action.Lead.Email,
                Type = action.Type,
                Status = action.Status,
                ScheduledFor = action.ScheduledFor,
                CompletedAt = action.CompletedAt,
                ResponsibleUserId = action.ResponsibleUserId,
                ResponsibleName = action.ResponsibleUser?.FullName,
                Notes = action.Notes,
                CreatedAt = action.CreatedAt
            };
        }

        private ActionListItemDto MapToListItem(ActionItem action)
        {
            return new ActionListItemDto
            {
                Id = action.Id,
                LeadId = action.LeadId,
                LeadName = action.Lead.Name,
                LeadPhone = action.Lead.Phone,
                LeadEmail = action.Lead.Email,
                Type = action.Type,
                Status = action.Status,
                ScheduledFor = action.ScheduledFor,
                CompletedAt = action.CompletedAt,
                ResponsibleUserId = action.ResponsibleUserId,
                ResponsibleName = action.ResponsibleUser?.FullName,
                Notes = action.Notes
            };
        }
    }
}
