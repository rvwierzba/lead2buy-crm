using System.Globalization;
using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LeadImportController : ControllerBase
    {
        private readonly ILeadImportService _leadImportService;

        public LeadImportController(ILeadImportService leadImportService)
        {
            _leadImportService = leadImportService;
        }

        // GET /api/leadimport/template
        [HttpGet("template")]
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
            using var csv = new CsvHelper.CsvWriter(writer, CultureInfo.InvariantCulture);

            foreach (var header in headers) csv.WriteField(header);
            csv.NextRecord();

            writer.Flush();
            return File(memoryStream.ToArray(), "text/csv", "modelo_importacao_leads.csv");
        }

        // POST /api/leadimport/csv
        [HttpPost("csv")]
        public async Task<ActionResult<LeadImportResultDto>> ImportCsv([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Arquivo CSV não enviado ou vazio.");

            var result = await _leadImportService.ImportFromCsvAsync(file);

            if (result.Errors.Any())
                return BadRequest(new { message = "Ocorreram erros ao importar o arquivo.", result });

            return Ok(result);
        }
    }
}
