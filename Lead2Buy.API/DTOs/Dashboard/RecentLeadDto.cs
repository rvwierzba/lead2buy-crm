using System;

namespace Lead2Buy.API.DTOs.Dashboard
{
    public class RecentLeadDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        
        public string Source { get; set; } = string.Empty;
    }

}