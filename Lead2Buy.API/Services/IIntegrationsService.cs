// Services/IIntegrationsService.cs
using Lead2Buy.API.DTOs.N8N;

namespace Lead2Buy.API.Services;

public interface IIntegrationsService
{
    Task<Guid?> ReceiveLeadAsync(N8nLeadRequestDto req, string? apiKeyHeader);
}
