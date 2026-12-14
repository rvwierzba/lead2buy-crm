using System.Security.Claims;
using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/files")]
    [Authorize(Policy = "UserOrAdmin")]
    public class FilesController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public FilesController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var files = await _db.LeadFiles
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new
                {
                    f.Id,
                    f.LeadId,
                    name = f.FileName,
                    f.FileName,
                    f.ContentType,
                    f.SizeBytes,
                    f.CreatedAt
                })
                .ToListAsync();

            return Ok(files);
        }

        [HttpGet("lead/{leadId:guid}")]
        public async Task<IActionResult> ListByLead(Guid leadId)
        {
            var files = await _db.LeadFiles
                .Where(f => f.LeadId == leadId)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new
                {
                    f.Id,
                    f.LeadId,
                    name = f.FileName,
                    f.FileName,
                    f.ContentType,
                    f.SizeBytes,
                    f.CreatedAt
                })
                .ToListAsync();

            return Ok(files);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            return await SaveFileAsync(null, file);
        }

        [HttpPost("upload/{leadId:guid}")]
        public async Task<IActionResult> UploadForLead(Guid leadId, IFormFile file)
        {
            return await SaveFileAsync(leadId, file);
        }

        private async Task<IActionResult> SaveFileAsync(Guid? leadId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Arquivo inválido." });

            var uploadsRoot = Path.Combine(_env.ContentRootPath, "uploads");
            Directory.CreateDirectory(uploadsRoot);

            var id = Guid.NewGuid();
            var safeFileName = Path.GetFileName(file.FileName);
            var diskPath = Path.Combine(uploadsRoot, $"{id}_{safeFileName}");

            await using (var stream = new FileStream(diskPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId);

            var entity = new LeadFile
            {
                Id = id,
                LeadId = leadId,
                FileName = safeFileName,
                ContentType = file.ContentType ?? "application/octet-stream",
                SizeBytes = file.Length,
                StoragePath = diskPath,
                UploadedByUserId = userId == Guid.Empty ? null : userId,
                CreatedAt = DateTime.UtcNow
            };

            _db.LeadFiles.Add(entity);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                entity.Id,
                entity.LeadId,
                name = entity.FileName,
                entity.FileName,
                entity.ContentType,
                entity.SizeBytes,
                entity.CreatedAt
            });
        }

        [HttpGet("{id:guid}/download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var entity = await _db.LeadFiles.FirstOrDefaultAsync(f => f.Id == id);
            if (entity == null || !System.IO.File.Exists(entity.StoragePath))
                return NotFound();

            var bytes = await System.IO.File.ReadAllBytesAsync(entity.StoragePath);
            return File(bytes, entity.ContentType, entity.FileName);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _db.LeadFiles.FirstOrDefaultAsync(f => f.Id == id);
            if (entity == null) return NotFound();

            if (System.IO.File.Exists(entity.StoragePath))
                System.IO.File.Delete(entity.StoragePath);

            _db.LeadFiles.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
