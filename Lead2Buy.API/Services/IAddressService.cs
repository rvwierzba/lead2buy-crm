// Services/IAddressService.cs
using Lead2Buy.API.DTOs.Address;

namespace Lead2Buy.API.Services;

public interface IAddressService
{
    Task<ViaCepResponseDto?> GetAddressByCepAsync(string cep);
}
