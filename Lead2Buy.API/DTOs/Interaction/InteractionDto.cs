using System;

namespace Lead2Buy.API.DTOs.Interaction
{
    public class InteractionDto
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
