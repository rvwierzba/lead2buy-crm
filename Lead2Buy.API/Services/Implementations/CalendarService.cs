using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Calendar;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Lead2Buy.API.Services.Implementations
{
    public class CalendarService : ICalendarService
    {
        private readonly AppDbContext _db;

        public CalendarService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<DailyCalendarDto> GetDailyCalendarAsync(DateTime date, Guid? responsibleId = null)
        {
            var start = date.Date;
            var end = start.AddDays(1);

            // Ações do dia
            var actionsQuery = _db.Actions
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .Where(a =>
                    a.ScheduledFor != null &&
                    a.ScheduledFor >= start &&
                    a.ScheduledFor < end);

            if (responsibleId.HasValue)
                actionsQuery = actionsQuery.Where(a => a.ResponsibleUserId == responsibleId.Value);

            var actions = await actionsQuery.ToListAsync();

            // Agendamentos do dia
            var appointmentsQuery = _db.Appointments
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .Where(a => a.ScheduledAt >= start && a.ScheduledAt < end);

            if (responsibleId.HasValue)
                appointmentsQuery = appointmentsQuery.Where(a => a.ResponsibleUserId == responsibleId.Value);

            var appointments = await appointmentsQuery.ToListAsync();

            // Resumo
            var summary = new DailyCalendarSummaryDto
            {
                Date = start,
                ResponsibleUserId = responsibleId,
                ResponsibleName = responsibleId.HasValue
                    ? appointments.FirstOrDefault(a => a.ResponsibleUserId == responsibleId)?.ResponsibleUser?.FullName
                      ?? actions.FirstOrDefault(a => a.ResponsibleUserId == responsibleId)?.ResponsibleUser?.FullName
                    : null,

                TotalActions = actions.Count,
                TotalPendingActions = actions.Count(a => a.Status == ActionStatus.Pending),
                TotalCompletedActions = actions.Count(a => a.Status == ActionStatus.Completed),
                TotalOverdueActions = actions.Count(a =>
                    a.Status == ActionStatus.Pending &&
                    a.ScheduledFor.HasValue &&
                    a.ScheduledFor.Value.Date < start.Date),

                TotalAppointments = appointments.Count,
                TotalAttendedAppointments = appointments.Count(a => a.Attended == true),
                TotalNotAttendedAppointments = appointments.Count(a => a.Attended == false),

                HotLeadsCount = actions.Select(a => a.Lead)
                    .Concat(appointments.Select(ap => ap.Lead))
                    .Where(l => l.Temperature == LeadTemperature.Hot)
                    .DistinctBy(l => l.Id).Count(),

                WarmLeadsCount = actions.Select(a => a.Lead)
                    .Concat(appointments.Select(ap => ap.Lead))
                    .Where(l => l.Temperature == LeadTemperature.Warm)
                    .DistinctBy(l => l.Id).Count(),

                ColdLeadsCount = actions.Select(a => a.Lead)
                    .Concat(appointments.Select(ap => ap.Lead))
                    .Where(l => l.Temperature == LeadTemperature.Cold)
                    .DistinctBy(l => l.Id).Count()
            };

            var actionsDto = actions.Select(a => new CalendarActionItemDto
            {
                ActionId = a.Id,
                LeadId = a.LeadId,
                LeadName = a.Lead.Name,
                LeadPhone = a.Lead.Phone,
                LeadEmail = a.Lead.Email,
                Type = a.Type,
                Status = a.Status,
                ScheduledFor = a.ScheduledFor,
                ResponsibleUserId = a.ResponsibleUserId,
                ResponsibleName = a.ResponsibleUser?.FullName,
                Temperature = a.Lead.Temperature
            }).ToList();

            var appointmentsDto = appointments.Select(ap => new CalendarAppointmentItemDto
            {
                AppointmentId = ap.Id,
                LeadId = ap.LeadId,
                LeadName = ap.Lead.Name,
                LeadPhone = ap.Lead.Phone,
                LeadEmail = ap.Lead.Email,
                ScheduledAt = ap.ScheduledAt,
                Attended = ap.Attended,
                ResponsibleUserId = ap.ResponsibleUserId,
                ResponsibleName = ap.ResponsibleUser?.FullName
            }).ToList();

            return new DailyCalendarDto
            {
                Summary = summary,
                Actions = actionsDto,
                Appointments = appointmentsDto
            };
        }

        public async Task<IReadOnlyList<OverdueItemDto>> GetOverdueActionsAsync(
            Guid? responsibleId = null,
            DateTime? until = null)
        {
            var limit = (until ?? DateTime.UtcNow).Date;

            var query = _db.Actions
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .Where(a =>
                    a.Status == ActionStatus.Pending &&
                    a.ScheduledFor != null &&
                    a.ScheduledFor.Value.Date < limit);

            if (responsibleId.HasValue)
                query = query.Where(a => a.ResponsibleUserId == responsibleId.Value);

            var list = await query
                .OrderBy(a => a.ScheduledFor)
                .ToListAsync();

            return list.Select(a => new OverdueItemDto
            {
                ActionId = a.Id,
                LeadId = a.LeadId,
                LeadName = a.Lead.Name,
                LeadPhone = a.Lead.Phone,
                LeadEmail = a.Lead.Email,
                Type = a.Type,
                ScheduledFor = a.ScheduledFor,
                ResponsibleUserId = a.ResponsibleUserId,
                ResponsibleName = a.ResponsibleUser?.FullName,
                Temperature = a.Lead.Temperature
            }).ToList();
        }
    }
}
