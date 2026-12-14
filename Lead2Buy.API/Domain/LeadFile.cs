using System;

namespace Lead2Buy.API.Domain
{
    public class LeadFile
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? LeadId { get; set; }
        public Lead? Lead { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = "application/octet-stream";
        public long SizeBytes { get; set; }
        public string StoragePath { get; set; } = string.Empty;
        public Guid? UploadedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
