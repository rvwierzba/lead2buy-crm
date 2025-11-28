// Services/IAddressService.cs
using Lead2Buy.API.Dtos.Address;

namespace Lead2Buy.API.Services;

public interface IAddressService
{
    Task<ViaCepResponseDto?> GetAddressByCepAsync(string cep);
}
