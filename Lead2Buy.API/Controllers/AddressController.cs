using Lead2Buy.API.Dtos.Address;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _service;

        public AddressController(IAddressService service)
        {
            _service = service;
        }

        // GET: api/address/cep/01001000
        [HttpGet("cep/{cep}")]
        public async Task<IActionResult> GetAddressByCep(string cep)
        {
            try
            {
                var viaCepResponse = await _service.GetAddressByCepAsync(cep);

                if (viaCepResponse == null)
                    return NotFound("CEP não encontrado ou não foi possível consultar.");

                return Ok(viaCepResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno ao consultar o CEP: {ex.Message}");
            }
        }
    }
}
