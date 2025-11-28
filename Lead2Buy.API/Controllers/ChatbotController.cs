using Lead2Buy.API.Dtos.Chatbot;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatbotController : ControllerBase
    {
        private readonly IChatbotService _service;

        public ChatbotController(IChatbotService service)
        {
            _service = service;
        }

        [HttpPost("converse")]
        public async Task<IActionResult> Converse([FromBody] ChatRequestDto request)
        {
            var response = await _service.ConverseAsync(request);
            if (response == null)
                return BadRequest("Erro ao se comunicar com o Ollama ou prompt inválido.");

            return Ok(response);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost("converse-with-attachment")]
        public async Task<IActionResult> ConverseWithAttachment([FromForm] ChatRequestDto request, IFormFile file)
        {
            var success = await _service.ConverseWithAttachmentAsync(request, file);
            return success
                ? Ok(new { message = "Arquivo enviado e trabalho de OCR enfileirado com sucesso." })
                : BadRequest("Falha ao processar o arquivo ou prompt inválido.");
        }
    }
}
