using System;
using Lead2Buy.API.Data;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize(Policy = "UserOrAdmin")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboard;
        private readonly AppDbContext _db;

        public DashboardController(IDashboardService dashboard, AppDbContext db)
        {
            _dashboard = dashboard;
            _db = db;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview([FromQuery] DateTime? referenceDate)
        {
            var result = await _dashboard.GetOverviewAsync(referenceDate);
            return Ok(result);
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var overview = await _dashboard.GetOverviewAsync();
            var revenue = await _db.ConvertedClients.SumAsync(c => (decimal?)c.PaidValue) ?? 0m;
            var conversionRate = overview.TotalLeads > 0
                ? Math.Round((double)overview.TotalConvertedClients / overview.TotalLeads * 100, 1)
                : 0;

            return Ok(new
            {
                leads = overview.TotalLeads,
                opportunities = overview.TotalOpportunities,
                converted = overview.TotalConvertedClients,
                revenue,
                conversionRate,
                actionsPendingToday = overview.ActionsPendingToday,
                actionsOverdue = overview.ActionsOverdue,
                appointmentsToday = overview.AppointmentsToday
            });
        }

        [HttpGet("leads-over-time")]
        public async Task<IActionResult> GetLeadsOverTime([FromQuery] int days = 30)
        {
            var start = DateTime.UtcNow.Date.AddDays(-days);
            var leads = await _db.Leads
                .Where(l => l.CreatedAt >= start)
                .Select(l => l.CreatedAt)
                .ToListAsync();

            var grouped = leads
                .GroupBy(d => d.Date)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    date = g.Key.ToString("yyyy-MM-dd"),
                    count = g.Count()
                });

            return Ok(grouped);
        }

        [HttpGet("performance-by-source")]
        public async Task<IActionResult> GetPerformanceBySource()
        {
            var overview = await _dashboard.GetOverviewAsync();
            return Ok(overview.LeadsBySource);
        }

        [HttpGet("recent-leads")]
        public async Task<IActionResult> GetRecentLeads()
        {
            var recent = await _db.Leads
                .Include(l => l.Source)
                .Include(l => l.ResponsibleUser)
                .OrderByDescending(l => l.CreatedAt)
                .Take(10)
                .Select(l => new
                {
                    l.Id,
                    l.Name,
                    l.Email,
                    l.Phone,
                    l.Company,
                    l.Status,
                    l.Temperature,
                    SourceName = l.Source != null ? l.Source.Name : null,
                    ResponsibleName = l.ResponsibleUser != null ? l.ResponsibleUser.FullName : null,
                    l.CreatedAt
                })
                .ToListAsync();

            return Ok(recent);
        }

        [HttpGet("upcoming-tasks")]
        public async Task<IActionResult> GetUpcomingTasks()
        {
            var upcoming = await _db.Actions
                .Include(a => a.Lead)
                .Where(a => a.Status == ActionStatus.Pending)
                .OrderBy(a => a.ScheduledFor ?? a.CreatedAt)
                .Take(10)
                .Select(a => new
                {
                    a.Id,
                    a.LeadId,
                    LeadName = a.Lead.Name,
                    Type = a.Type.ToString(),
                    Status = a.Status.ToString(),
                    a.ScheduledFor,
                    a.Notes
                })
                .ToListAsync();

            return Ok(upcoming);
        }

        [HttpGet("admin-statistics")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAdminStatistics()
        {
            var overview = await _dashboard.GetOverviewAsync();
            var usersCount = await _db.Users.CountAsync(u => u.IsActive);
            var revenue = await _db.ConvertedClients.SumAsync(c => (decimal?)c.PaidValue) ?? 0m;
            return Ok(new
            {
                totalUsers = usersCount,
                totalLeads = overview.TotalLeads,
                totalOpportunities = overview.TotalOpportunities,
                totalConverted = overview.TotalConvertedClients,
                totalRevenue = revenue,
                actionsOverdue = overview.ActionsOverdue
            });
        }
    }
}
