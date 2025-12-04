// Services/AddressService.cs
using Lead2Buy.API.DTOs.Address;
using System.Text.Json;

namespace Lead2Buy.API.Services;

public class AddressService : IAddressService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AddressService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ViaCepResponseDto?> GetAddressByCepAsync(string cep)
    {
        var httpClient = _httpClientFactory.CreateClient();
        var viaCepUrl = $"https://viacep.com.br/ws/{cep}/json/";

        var response = await httpClient.GetAsync(viaCepUrl);
        if (!response.IsSuccessStatusCode) return null;

        var contentStream = await response.Content.ReadAsStreamAsync();
        var viaCepResponse = await JsonSerializer.DeserializeAsync<ViaCepResponseDto>(contentStream);

        if (viaCepResponse != null && viaCepResponse.Erro)
            return null;

        return viaCepResponse;
    }
}
