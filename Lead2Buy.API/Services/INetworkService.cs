// Services/INetworkService.cs
using Lead2Buy.API.DTOs.Network;
using Lead2Buy.API.Models;

namespace Lead2Buy.API.Services;

public interface INetworkService
{
    Task<List<NetworkContactDto>> GetNetworkContactsAsync(Guid userId);
    Task<NetworkContact> CreateNetworkContactAsync(Guid userId, CreateNetworkContactDto dto);
    Task<bool> UpdateNetworkContactAsync(Guid userId, Guid id, CreateNetworkContactDto dto);
    Task<bool> DeleteNetworkContactAsync(Guid userId, Guid id);
}
