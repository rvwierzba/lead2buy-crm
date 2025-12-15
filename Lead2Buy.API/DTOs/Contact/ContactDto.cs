using System.ComponentModel.DataAnnotations;
using System;

namespace Lead2Buy.API.DTOs.Contact
{
    public class ContactDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Facebook { get; set; }
        public string? Instagram { get; set; }
        public string? Whatsapp { get; set; }
        public string? X { get; set; }
        public string? Youtube { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }

        public Guid UserId { get; set; }
    }
}