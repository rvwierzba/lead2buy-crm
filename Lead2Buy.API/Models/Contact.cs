using System.ComponentModel.DataAnnotations;
using System;


namespace Lead2Buy.API.Models
{
    public class Contact
    {
         public Guid Id { get; set; }

        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Email { get; set; }

        public string? Facebook { get; set; }
        public string? Instagram { get; set; }
        public string? Whatsapp { get; set; }
        public string? X { get; set; }          // Twitter / X
        public string? Youtube { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        // ✅ Vínculo com o usuário
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

    }
}