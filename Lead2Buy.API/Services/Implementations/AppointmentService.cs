using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Appointments;
using Lead2Buy.API.DTOs.Attendance;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Lead2Buy.API.Services.Implementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly AppDbContext _db;

        public AppointmentService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<AppointmentDetailDto> CreateAsync(AppointmentCreateDto dto)
        {
            var leadExists = await _db.Leads.AnyAsync(l => l.Id == dto.LeadId);
            if (!leadExists)
                throw new Exception("Lead não encontrado.");

            var appointment = new Appointment
            {
                LeadId = dto.LeadId,
                ScheduledAt = dto.ScheduledAt,
                ResponsibleUserId = dto.ResponsibleUserId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Appointments.Add(appointment);
            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(appointment.Id);
        }

        public async Task<AppointmentDetailDto> UpdateAsync(Guid id, AppointmentUpdateDto dto)
        {
            var appointment = await _db.Appointments
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                throw new Exception("Agendamento não encontrado.");

            appointment.ScheduledAt = dto.ScheduledAt;
            appointment.ResponsibleUserId = dto.ResponsibleUserId;

            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(appointment.Id);
        }

        public async Task DeleteAsync(Guid id)
        {
            var appointment = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
            if (appointment == null)
                throw new Exception("Agendamento não encontrado.");

            _db.Appointments.Remove(appointment);
            await _db.SaveChangesAsync();
        }

        public async Task<AppointmentDetailDto?> GetByIdAsync(Guid id)
        {
            return await MapToDetailDtoAsync(id);
        }

        public async Task<IReadOnlyList<AppointmentDetailDto>> GetByLeadAsync(Guid leadId)
        {
            var list = await _db.Appointments
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .Where(a => a.LeadId == leadId)
                .OrderByDescending(a => a.ScheduledAt)
                .ToListAsync();

            return list.Select(MapToDetail).ToList();
        }

        public async Task<AppointmentDetailDto> RegisterAttendanceAsync(Guid id, AttendanceDto dto)
        {
            var appointment = await _db.Appointments
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                throw new Exception("Agendamento não encontrado.");

            appointment.Attended = dto.Attended;
            appointment.ResponsibleUserId = dto.ResponsibleUserId;

            // Atualiza o Lead com próxima interação
            if (dto.NextInteractionDate.HasValue)
            {
                appointment.Lead.NextActionDate = dto.NextInteractionDate;
            }

            // Salva objetivo da próxima tentativa como nota
            if (!string.IsNullOrWhiteSpace(dto.NextObjective))
            {
                appointment.Lead.Notes = dto.NextObjective;
            }

            await _db.SaveChangesAsync();

            return await MapToDetailDtoAsync(appointment.Id);
        }

        private async Task<AppointmentDetailDto?> MapToDetailDtoAsync(Guid id)
        {
            var a = await _db.Appointments
                .Include(a => a.Lead)
                .Include(a => a.ResponsibleUser)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (a == null) return null;

            return MapToDetail(a);
        }

        private AppointmentDetailDto MapToDetail(Appointment a)
        {
            return new AppointmentDetailDto
            {
                Id = a.Id,
                LeadId = a.LeadId,
                LeadName = a.Lead.Name,
                LeadPhone = a.Lead.Phone,
                LeadEmail = a.Lead.Email,
                ScheduledAt = a.ScheduledAt,
                Attended = a.Attended,
                ResponsibleUserId = a.ResponsibleUserId,
                ResponsibleName = a.ResponsibleUser?.FullName,
                CreatedAt = a.CreatedAt
            };
        }
    }
}
