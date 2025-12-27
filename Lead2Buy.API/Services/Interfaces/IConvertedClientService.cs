using System;
using Lead2Buy.API.DTOs.ConvertedClients;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IConvertedClientService
    {
        Task<ConvertedClientDetailDto> CreateAsync(ConvertedClientCreateDto dto);
        Task<ConvertedClientDetailDto> UpdateAsync(Guid id, ConvertedClientUpdateDto dto);
        Task DeleteAsync(Guid id);

        Task<ConvertedClientDetailDto?> GetByIdAsync(Guid id);
        Task<ConvertedClientDetailDto?> GetByLeadIdAsync(Guid leadId);
    }
}
