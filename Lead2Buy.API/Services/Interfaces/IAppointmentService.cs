using System;
using Lead2Buy.API.DTOs.Appointments;
using Lead2Buy.API.DTOs.Attendance;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentDetailDto> CreateAsync(AppointmentCreateDto dto);
        Task<AppointmentDetailDto> UpdateAsync(Guid id, AppointmentUpdateDto dto);
        Task DeleteAsync(Guid id);

        Task<AppointmentDetailDto?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<AppointmentDetailDto>> GetByLeadAsync(Guid leadId);

        Task<AppointmentDetailDto> RegisterAttendanceAsync(Guid id, AttendanceDto dto);
    }
}
