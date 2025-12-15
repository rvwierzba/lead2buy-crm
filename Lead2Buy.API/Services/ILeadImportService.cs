using Lead2Buy.API.DTOs.Leads;
using Microsoft.AspNetCore.Http;

namespace Lead2Buy.API.Services
{
    public interface ILeadImportService
    {
        Task<LeadImportResultDto> ImportFromCsvAsync(IFormFile file);
    }
}
