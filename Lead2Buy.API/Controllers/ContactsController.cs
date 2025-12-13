using System.Globalization;
using System.IO;
using CsvHelper;
using Lead2Buy.API.DTOs.Contact;
using Lead2Buy.API.DTOs.Timeline;
using Lead2Buy.API.DTOs.Interaction;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lead2Buy.API.Data; // ✅ Necessário para acessar o DbContext
using System.Security.Claims;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ContactsController : ControllerBase
    {
        private readonly IContactsService _service;
        private readonly ApplicationDbContext _context; // ✅ Para buscar FunnelStage

        public ContactsController(IContactsService service, ApplicationDbContext context)
        {
            _service = service;
            _context = context;
        }

        // GET /api/contacts?search=...&stageId=...
        [HttpGet]
        public async Task<IActionResult> GetContacts([FromQuery] string? search = null, [FromQuery] Guid? stageId = null)
        {
            var contacts = await _service.GetContactsAsync(search, stageId);
            return Ok(contacts);
        }

        // GET /api/contacts/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetContactById(Guid id)
        {
            var contact = await _service.GetContactByIdAsync(id);
            return contact is null ? NotFound("Contato não encontrado.") : Ok(contact);
        }

        // ✅ POST /api/contacts — AGORA COM FUNIL E RESPONSÁVEL AUTOMÁTICOS
        [HttpPost]
        public async Task<IActionResult> CreateContact(CreateContactDto request)
        {
            // ✅ 1. Buscar estágio inicial do funil ("Lead")
            var defaultStage = await _context.FunnelStages
                .FirstOrDefaultAsync(x => x.Name == "Lead");

            if (defaultStage == null)
                return BadRequest("Estágio inicial do funil não encontrado.");

            // ✅ 2. Obter o ID do usuário logado (claim 'sub')
            var userIdClaim = User.FindFirst("sub")?.Value;
            Guid? responsibleUserId = null;

            if (userIdClaim != null && Guid.TryParse(userIdClaim, out var parsedUserId))
                responsibleUserId = parsedUserId;

            // ✅ 3. Enviar esses valores para o serviço
            request.FunnelStageId = defaultStage.Id;
            request.ResponsibleUserId = responsibleUserId;

            // ✅ 4. Criar contato normalmente
            var contact = await _service.CreateContactAsync(request);

            return CreatedAtAction(nameof(GetContactById), new { id = contact.Id }, contact);
        }

        // PUT /api/contacts/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(Guid id, UpdateContactDto request)
        {
            var contact = await _service.UpdateContactAsync(id, request);
            return contact is null ? NotFound("Contato não encontrado.") : Ok(contact);
        }

        // DELETE /api/contacts/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(Guid id)
        {
            var deleted = await _service.DeleteContactAsync(id);
            return deleted ? NoContent() : NotFound("Contato não encontrado.");
        }

        // POST /api/contacts/{contactId}/interactions
        [HttpPost("{contactId}/interactions")]
        public async Task<IActionResult> AddInteraction(Guid contactId, CreateInteractionDto request)
        {
            var interaction = await _service.AddInteractionAsync(contactId, request);
            return interaction is null
                ? NotFound("Contato não encontrado.")
                : CreatedAtAction(nameof(GetContactById), new { id = contactId }, interaction);
        }

        // GET /api/contacts/export
        [HttpGet("export")]
        public async Task<IActionResult> ExportContacts()
        {
            var bytes = await _service.ExportContactsCsvAsync();
            return File(bytes, "text/csv", $"contatos_{DateTime.UtcNow:yyyyMMddHHmmss}.csv");
        }

        // GET /api/contacts/import-template
        [HttpGet("import-template")]
        public IActionResult DownloadImportTemplate()
        {
            var headers = new[]
            {
                "Name*", "PhoneNumber*", "Email", "Source", "Gender", "DateOfBirth",
                "Cep", "Street", "Number", "Neighborhood", "City", "State",
                "Observations", "FunnelStage"
            };

            using var memoryStream = new MemoryStream();
            using var writer = new StreamWriter(memoryStream, System.Text.Encoding.UTF8);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            foreach (var header in headers) csv.WriteField(header);
            csv.NextRecord();

            writer.Flush();
            return File(memoryStream.ToArray(), "text/csv", "modelo_importacao_contatos.csv");
        }

        // POST /api/contacts/import
        [HttpPost("import")]
        public async Task<IActionResult> ImportContacts(IFormFile file)
        {
            var (importedCount, errors) = await _service.ImportContactsCsvAsync(file);
            if (errors.Any())
                return BadRequest(new { message = "Ocorreram erros de validação no arquivo.", errors });

            return Ok(new { message = $"{importedCount} contatos importados com sucesso." });
        }

        // GET /api/contacts/{contactId}/timeline
        [HttpGet("{contactId}/timeline")]
        public async Task<IActionResult> GetTimeline(Guid contactId)
        {
            var timeline = await _service.GetTimelineAsync(contactId);
            return Ok(timeline);
        }
    }
}
