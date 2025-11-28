using Lead2Buy.API.DTOs.N8N;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IntegrationsController : ControllerBase
    {
        private readonly IIntegrationsService _service;

        public IntegrationsController(IIntegrationsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Recebe leads do N8N (Evolution) e cria um contato.
        /// </summary>
        [HttpPost("n8n/evolution/lead")]
        public async Task<IActionResult> ReceiveLead([FromBody] N8nLeadRequestDto req)
        {
            var apiKeyHeader = Request.Headers["X-Api-Key"].FirstOrDefault();
            var contactId = await _service.ReceiveLeadAsync(req, apiKeyHeader);

            if (contactId == null)
                return Unauthorized("Invalid API key");

            return Ok(new { contactId });
        }
    }
}
