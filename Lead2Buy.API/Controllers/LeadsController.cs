using Lead2Buy.API.DTOs.Timeline;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // se quiser proteger os endpoints
    public class LeadsController : ControllerBase
    {
        private readonly ILeadsService _service;

        public LeadsController(ILeadsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Retorna a timeline consolidada de um lead (tarefas, interações, atividades).
        /// </summary>
        [HttpGet("{contactId}/timeline")]
        public async Task<IActionResult> GetTimeline(Guid contactId)
        {
            var timeline = await _service.GetTimelineAsync(contactId);
            return Ok(timeline);
        }
    }
}
