using System;
using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Actions.Completion;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services.Implementations
{
    public class ActionCompletionService : IActionCompletionService
    {
        private readonly AppDbContext _db;

        public ActionCompletionService(AppDbContext db)
        {
            _db = db;
        }

        public async Task CompleteStep1Async(Guid actionId, ActionCompleteStep1Dto dto)
        {
            var action = await _db.Actions
                .Include(a => a.Lead)
                .FirstOrDefaultAsync(a => a.Id == actionId);

            if (action == null)
                throw new Exception("Ação não encontrada.");

            // Apenas registra informações iniciais
            action.Notes = dto.Notes;
            action.Lead.Notes = dto.Result; // Resultado do contato

            await _db.SaveChangesAsync();
        }

        public async Task CompleteStep2Async(Guid actionId, ActionCompleteStep2Dto dto)
        {
            var action = await _db.Actions
                .Include(a => a.Lead)
                .FirstOrDefaultAsync(a => a.Id == actionId);

            if (action == null)
                throw new Exception("Ação não encontrada.");

            // Atualiza temperatura
            if (dto.Temperature.HasValue)
                action.Lead.Temperature = dto.Temperature;

            // Se foi agendado, cria Appointment
            if (dto.WasScheduled && dto.ScheduledFor.HasValue)
            {
                var appointment = new Appointment
                {
                    LeadId = action.LeadId,
                    ScheduledAt = dto.ScheduledFor.Value,
                    ResponsibleUserId = action.ResponsibleUserId
                };

                _db.Appointments.Add(appointment);
            }

            await _db.SaveChangesAsync();
        }

        public async Task CompleteStep3Async(Guid actionId, ActionCompleteStep3Dto dto)
        {
            var action = await _db.Actions
                .Include(a => a.Lead)
                .FirstOrDefaultAsync(a => a.Id == actionId);

            if (action == null)
                throw new Exception("Ação não encontrada.");

            // Marca ação como concluída
            action.Status = ActionStatus.Completed;
            action.CompletedAt = DateTime.UtcNow;

            // Atualiza próxima ação do Lead
            action.Lead.NextActionDate = dto.NextActionDate;

            // Cria nova ação se houver próxima
            if (dto.NextActionType != ActionType.Other)
            {
                var nextAction = new ActionItem
                {
                    LeadId = action.LeadId,
                    Type = dto.NextActionType,
                    Status = ActionStatus.Pending,
                    ScheduledFor = dto.NextActionDate,
                    ResponsibleUserId = dto.ResponsibleUserId,
                    Notes = dto.Notes
                };

                _db.Actions.Add(nextAction);
            }

            await _db.SaveChangesAsync();
        }
    }
}
