using System;

namespace Lead2Buy.API.Domain
{
    public class NetworkContact
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Company { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Role { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
