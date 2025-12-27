using System;

namespace Lead2Buy.API.DTOs.Sources
{
    public class LeadSourceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
