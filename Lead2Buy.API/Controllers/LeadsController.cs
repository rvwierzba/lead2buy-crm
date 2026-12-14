using System.Globalization;
using System.Text;
using CsvHelper;
using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/leads")]
    [Authorize(Policy = "UserOrAdmin")]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadService _leads;

        public LeadsController(ILeadService leads)
        {
            _leads = leads;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] LeadStatus? status,
            [FromQuery] Guid? responsibleId,
            [FromQuery] Guid? sourceId,
            [FromQuery] string? search)
        {
            var result = await _leads.GetAllAsync(status, responsibleId, sourceId, search);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var lead = await _leads.GetByIdAsync(id);

            if (lead == null)
                return NotFound();

            return Ok(lead);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LeadCreateDto dto)
        {
            var created = await _leads.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, LeadUpdateDto dto)
        {
            var updated = await _leads.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _leads.DeleteAsync(id);
            return NoContent();
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] LeadStatusDto dto)
        {
            var existing = await _leads.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            var updated = await _leads.UpdateAsync(id, new LeadUpdateDto
            {
                Name = existing.Name,
                Phone = existing.Phone,
                Email = existing.Email,
                Company = existing.Company,
                Gender = existing.Gender,
                BirthDate = existing.BirthDate,
                SourceId = existing.SourceId,
                ResponsibleUserId = existing.ResponsibleUserId,
                Status = dto.Status,
                Temperature = existing.Temperature,
                NextActionDate = existing.NextActionDate,
                Notes = existing.Notes,
                Cep = existing.Cep,
                Street = existing.Street,
                Number = existing.Number,
                Neighborhood = existing.Neighborhood,
                City = existing.City,
                State = existing.State
            });
            return Ok(updated);
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportCsv()
        {
            var leads = await _leads.GetAllAsync();
            using var memoryStream = new MemoryStream();
            await using var writer = new StreamWriter(memoryStream, new UTF8Encoding(true));
            await using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            csv.WriteRecords(leads.Select(l => new
            {
                l.Id,
                l.Name,
                l.Phone,
                l.Email,
                l.Company,
                Status = l.Status.ToString(),
                Temperature = l.Temperature?.ToString() ?? "",
                Source = l.SourceName ?? "",
                Responsible = l.ResponsibleName ?? "",
                CreatedAt = l.CreatedAt.ToString("yyyy-MM-dd HH:mm")
            }));

            await writer.FlushAsync();
            return File(memoryStream.ToArray(), "text/csv", $"leads-{DateTime.UtcNow:yyyyMMdd}.csv");
        }

        [HttpGet("import-template")]
        public IActionResult DownloadTemplate()
        {
            var csvContent = "Name,Phone,Email,Company,Notes\nJoão Exemplo,(11) 99999-8888,joao@empresa.com,Empresa Exemplo,Lead importado via CSV\n";
            return File(Encoding.UTF8.GetBytes(csvContent), "text/csv", "leads-template.csv");
        }

        [HttpPost("import")]
        public async Task<IActionResult> ImportCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Arquivo CSV inválido." });

            var createdCount = 0;
            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            if (await csv.ReadAsync())
            {
                csv.ReadHeader();
                while (await csv.ReadAsync())
                {
                    var name = csv.GetField("Name") ?? csv.GetField("Nome");
                    var phone = csv.GetField("Phone") ?? csv.GetField("Telefone") ?? "(00) 00000-0000";
                    if (string.IsNullOrWhiteSpace(name)) continue;

                    await _leads.CreateAsync(new LeadCreateDto
                    {
                        Name = name.Trim(),
                        Phone = phone.Trim(),
                        Email = csv.TryGetField<string>("Email", out var email) ? email : null,
                        Company = csv.TryGetField<string>("Company", out var company) ? company : null,
                        Notes = csv.TryGetField<string>("Notes", out var notes) ? notes : null,
                        Status = LeadStatus.Novo
                    });
                    createdCount++;
                }
            }

            return Ok(new { imported = createdCount, message = $"{createdCount} lead(s) importado(s) com sucesso." });
        }
    }

    public class LeadStatusDto
    {
        public LeadStatus Status { get; set; }
    }
}
