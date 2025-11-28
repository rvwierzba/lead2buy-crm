using Lead2Buy.API.DTOs.Network;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NetworkController : ControllerBase
    {
        private readonly INetworkService _service;

        public NetworkController(INetworkService service)
        {
            _service = service;
        }

        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> GetNetworkContacts()
        {
            var userId = GetUserId();
            var contacts = await _service.GetNetworkContactsAsync(userId);
            return Ok(contacts);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNetworkContact([FromBody] CreateNetworkContactDto dto)
        {
            var userId = GetUserId();
            var newContact = await _service.CreateNetworkContactAsync(userId, dto);
            return CreatedAtAction(nameof(GetNetworkContacts), new { id = newContact.Id }, newContact);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNetworkContact(Guid id, [FromBody] CreateNetworkContactDto dto)
        {
            var userId = GetUserId();
            var updated = await _service.UpdateNetworkContactAsync(userId, id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNetworkContact(Guid id)
        {
            var userId = GetUserId();
            var deleted = await _service.DeleteNetworkContactAsync(userId, id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
