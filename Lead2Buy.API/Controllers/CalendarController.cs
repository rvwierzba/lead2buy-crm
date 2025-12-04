using Lead2Buy.API.DTOs.Task;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Lead2Buy.API.Models;


namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CalendarController : ControllerBase
    {
        private readonly ICalendarService _service;

        public CalendarController(ICalendarService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserCalendar(Guid userId, [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var tasks = await _service.GetUserCalendarAsync(userId, from, to);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CrmTask task)
        {
            var newTask = await _service.CreateTaskAsync(task);
            return CreatedAtAction(nameof(GetUserCalendar),
                new { userId = newTask.UserId, from = newTask.DueDate, to = newTask.DueDate }, newTask);
        }

        [HttpPut("{taskId}/complete")]
        public async Task<IActionResult> CompleteTask(Guid taskId)
        {
            var task = await _service.CompleteTaskAsync(taskId);
            return task == null ? NotFound() : Ok(task);
        }

        [HttpDelete("{taskId}")]
        public async Task<IActionResult> DeleteTask(Guid taskId)
        {
            var deleted = await _service.DeleteTaskAsync(taskId);
            return deleted ? NoContent() : NotFound();
        }
    }
}
