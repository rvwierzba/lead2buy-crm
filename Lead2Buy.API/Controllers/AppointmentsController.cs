using Lead2Buy.API.DTOs.Appointments;
using Lead2Buy.API.DTOs.Attendance;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/appointments")]
    [Authorize(Policy = "UserOrAdmin")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointments;

        public AppointmentsController(IAppointmentService appointments)
        {
            _appointments = appointments;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _appointments.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("by-lead/{leadId:guid}")]
        public async Task<IActionResult> GetByLead(Guid leadId)
        {
            var list = await _appointments.GetByLeadAsync(leadId);
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AppointmentCreateDto dto)
        {
            var created = await _appointments.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, AppointmentUpdateDto dto)
        {
            var updated = await _appointments.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpPost("{id:guid}/attendance")]
        public async Task<IActionResult> RegisterAttendance(Guid id, AttendanceDto dto)
        {
            var updated = await _appointments.RegisterAttendanceAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _appointments.DeleteAsync(id);
            return NoContent();
        }
    }
}
