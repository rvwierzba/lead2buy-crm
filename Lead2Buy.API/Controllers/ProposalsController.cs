using System.Text;
using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/proposals")]
    [Authorize(Policy = "UserOrAdmin")]
    public class ProposalsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProposalsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var items = await _db.Proposals
                .Include(p => p.Lead)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new
                {
                    p.Id,
                    p.LeadId,
                    LeadName = p.Lead.Name,
                    p.Title,
                    p.Description,
                    p.Value,
                    p.Status,
                    p.ValidUntil,
                    p.CreatedAt,
                    p.UpdatedAt
                })
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet("lead/{leadId:guid}")]
        [HttpGet("/api/leads/{leadId:guid}/proposals")]
        public async Task<IActionResult> GetByLead(Guid leadId)
        {
            var items = await _db.Proposals
                .Where(p => p.LeadId == leadId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var proposal = await _db.Proposals.FirstOrDefaultAsync(p => p.Id == id);
            if (proposal == null) return NotFound();
            return Ok(proposal);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProposalRequest dto)
        {
            return await CreateInternal(dto.LeadId, dto);
        }

        [HttpPost("/api/leads/{leadId:guid}/proposals")]
        public async Task<IActionResult> CreateForLead(Guid leadId, [FromBody] ProposalRequest dto)
        {
            return await CreateInternal(leadId, dto);
        }

        private async Task<IActionResult> CreateInternal(Guid leadId, ProposalRequest dto)
        {
            if (leadId == Guid.Empty)
                return BadRequest(new { message = "LeadId é obrigatório." });

            var proposal = new Proposal
            {
                LeadId = leadId,
                Title = string.IsNullOrWhiteSpace(dto.Title) ? "Proposta Comercial" : dto.Title.Trim(),
                Description = dto.Description,
                Value = dto.Value,
                Status = string.IsNullOrWhiteSpace(dto.Status) ? "Draft" : dto.Status,
                ValidUntil = dto.ValidUntil ?? DateTime.UtcNow.AddDays(15),
                CreatedAt = DateTime.UtcNow
            };

            _db.Proposals.Add(proposal);
            await _db.SaveChangesAsync();
            return Ok(proposal);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProposalRequest dto)
        {
            var proposal = await _db.Proposals.FirstOrDefaultAsync(p => p.Id == id);
            if (proposal == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Title)) proposal.Title = dto.Title.Trim();
            proposal.Description = dto.Description ?? proposal.Description;
            proposal.Value = dto.Value;
            if (!string.IsNullOrWhiteSpace(dto.Status)) proposal.Status = dto.Status;
            proposal.ValidUntil = dto.ValidUntil ?? proposal.ValidUntil;
            proposal.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(proposal);
        }

        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] ProposalStatusRequest dto)
        {
            var proposal = await _db.Proposals.FirstOrDefaultAsync(p => p.Id == id);
            if (proposal == null) return NotFound();

            proposal.Status = dto.Status;
            proposal.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(proposal);
        }

        [HttpGet("{id:guid}/pdf")]
        public async Task<IActionResult> DownloadPdf(Guid id)
        {
            var proposal = await _db.Proposals.Include(p => p.Lead).FirstOrDefaultAsync(p => p.Id == id);
            if (proposal == null) return NotFound();

            var summary = $"PROPOSTA COMERCIAL - LEAD2BUY CRM\n" +
                          $"====================================\n" +
                          $"Título: {proposal.Title}\n" +
                          $"Cliente: {proposal.Lead.Name} ({proposal.Lead.Company ?? "-"})\n" +
                          $"Valor: R$ {proposal.Value:N2}\n" +
                          $"Status: {proposal.Status}\n" +
                          $"Validade: {proposal.ValidUntil?.ToString("dd/MM/yyyy") ?? "-"}\n\n" +
                          $"Descrição:\n{proposal.Description ?? "-"}\n";

            return File(Encoding.UTF8.GetBytes(summary), "text/plain", $"proposta-{proposal.Id}.txt");
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var proposal = await _db.Proposals.FirstOrDefaultAsync(p => p.Id == id);
            if (proposal == null) return NotFound();

            _db.Proposals.Remove(proposal);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }

    public class ProposalRequest
    {
        public Guid LeadId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Value { get; set; }
        public string? Status { get; set; }
        public DateTime? ValidUntil { get; set; }
    }

    public class ProposalStatusRequest
    {
        public string Status { get; set; } = "Draft";
    }
}
