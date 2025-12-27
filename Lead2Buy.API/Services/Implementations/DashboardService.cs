using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Dashboard;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Lead2Buy.API.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _db;

        public DashboardService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<DashboardOverviewDto> GetOverviewAsync(DateTime? referenceDate = null)
        {
            var today = (referenceDate ?? DateTime.UtcNow).Date;
            var tomorrow = today.AddDays(1);

            // Contadores principais
            var totalLeads = await _db.Leads.CountAsync();
            var totalOpportunities = await _db.Leads.CountAsync(l => l.Status == LeadStatus.Opportunity);
            var totalConverted = await _db.Leads.CountAsync(l => l.Status == LeadStatus.Converted);

            // Ações pendentes hoje
            var actionsPendingToday = await _db.Actions.CountAsync(a =>
                a.Status == ActionStatus.Pending &&
                a.ScheduledFor != null &&
                a.ScheduledFor >= today &&
                a.ScheduledFor < tomorrow);

            // Ações atrasadas
            var actionsOverdue = await _db.Actions.CountAsync(a =>
                a.Status == ActionStatus.Pending &&
                a.ScheduledFor != null &&
                a.ScheduledFor < today);

            // Agendamentos hoje
            var appointmentsToday = await _db.Appointments.CountAsync(ap =>
                ap.ScheduledAt >= today && ap.ScheduledAt < tomorrow);

            // Leads por temperatura
            var leadsByTemperature = await _db.Leads
                .Where(l => l.Temperature != null)
                .GroupBy(l => l.Temperature)
                .Select(g => new LeadsByTemperatureDto
                {
                    Temperature = g.Key!.Value,
                    Count = g.Count()
                })
                .ToListAsync();

            // Leads por origem
            var leadsBySource = await _db.Leads
                .GroupBy(l => new { l.SourceId, l.Source!.Name })
                .Select(g => new LeadsBySourceDto
                {
                    SourceId = g.Key.SourceId,
                    SourceName = g.Key.Name ?? "Sem origem",
                    Count = g.Count()
                })
                .ToListAsync();

            // Tratar leads sem origem (Source null)
            foreach (var item in leadsBySource.Where(i => i.SourceId == null))
            {
                item.SourceName = "Sem origem";
            }

            // Leads por responsável
            var leadsByResponsible = await _db.Leads
                .GroupBy(l => new { l.ResponsibleUserId, Name = l.ResponsibleUser!.FullName })
                .Select(g => new LeadsByResponsibleDto
                {
                    ResponsibleUserId = g.Key.ResponsibleUserId,
                    ResponsibleName = g.Key.Name ?? "Sem responsável",
                    Count = g.Count()
                })
                .ToListAsync();

            foreach (var item in leadsByResponsible.Where(i => i.ResponsibleUserId == null))
            {
                item.ResponsibleName = "Sem responsável";
            }

            return new DashboardOverviewDto
            {
                TotalLeads = totalLeads,
                TotalOpportunities = totalOpportunities,
                TotalConvertedClients = totalConverted,
                ActionsPendingToday = actionsPendingToday,
                ActionsOverdue = actionsOverdue,
                AppointmentsToday = appointmentsToday,
                LeadsByTemperature = leadsByTemperature,
                LeadsBySource = leadsBySource,
                LeadsByResponsible = leadsByResponsible
            };
        }
    }
}
