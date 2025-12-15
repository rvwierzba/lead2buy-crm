using CsvHelper;
using CsvHelper.Configuration;
using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Lead2Buy.API.Services
{
    public class LeadImportService : ILeadImportService
    {
        private readonly AppDbContext _context;
        private readonly ILeadsService _leadsService;

        public LeadImportService(AppDbContext context, ILeadsService leadsService)
        {
            _context = context;
            _leadsService = leadsService;
        }

        public async Task<LeadImportResultDto> ImportFromCsvAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Arquivo CSV inválido.");

            var result = new LeadImportResultDto();

            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ";",
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null
            });

            csv.Context.RegisterClassMap<LeadImportDtoMap>();

            var records = csv.GetRecords<LeadImportDto>().ToList();
            result.TotalRows = records.Count;

            // Cache de estágios
            var stagesCache = await _context.FunnelStages
                .ToDictionaryAsync(f => f.Name.ToLower().Trim(), f => f.Id);

            foreach (var row in records)
            {
                try
                {
                    // ✅ Validação mínima
                    if (string.IsNullOrWhiteSpace(row.Name) &&
                        string.IsNullOrWhiteSpace(row.Phone) &&
                        string.IsNullOrWhiteSpace(row.Email))
                    {
                        result.SkippedCount++;
                        result.Errors.Add("Linha ignorada: sem dados mínimos (nome/telefone/email).");
                        continue;
                    }

                    // ✅ Resolver estágio
                    if (!TryResolveFunnelStageId(row.FunnelStage, stagesCache, out var funnelStageId))
                    {
                        result.SkippedCount++;
                        result.Errors.Add($"Linha '{row.Name}': estágio '{row.FunnelStage}' não encontrado.");
                        continue;
                    }

                    // ✅ Criar Lead usando o LeadsService
                    var dto = new LeadCreateDto
                    {
                        Name = row.Name ?? string.Empty,
                        Phone = row.Phone,
                        Email = row.Email,
                        Source = row.Source,
                        Gender = row.Gender,
                        DateOfBirth = row.DateOfBirth,
                        Cep = row.Cep,
                        Street = row.Street,
                        Number = row.Number,
                        Neighborhood = row.Neighborhood,
                        City = row.City,
                        State = row.State,
                        Observations = row.Observations,
                        FunnelStageId = funnelStageId,
                        ResponsibleUserId = null // import não define responsável
                    };

                    await _leadsService.CreateLeadAsync(dto);

                    result.ImportedCount++;
                }
                catch (Exception ex)
                {
                    result.SkippedCount++;
                    result.Errors.Add($"Erro ao importar '{row.Name}': {ex.Message}");
                }
            }

            return result;
        }

        private bool TryResolveFunnelStageId(string? funnelStageName, Dictionary<string, Guid> cache, out Guid funnelStageId)
        {
            funnelStageId = Guid.Empty;

            if (string.IsNullOrWhiteSpace(funnelStageName))
                return false;

            var key = funnelStageName.Trim().ToLower();
            return cache.TryGetValue(key, out funnelStageId);
        }
    }
}
