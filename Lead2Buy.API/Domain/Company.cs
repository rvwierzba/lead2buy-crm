using System;
using System.Collections.Generic;

namespace Lead2Buy.API.Domain
{
    public class Company
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = "";
        public string NormalizedName { get; set; } = ""; // sempre lowercase para comparação

        public string Email { get; set; } = "";  // email comercial da empresa
        public string Phone { get; set; } = "";

        public string? Cep { get; set; }
        public string? Street { get; set; }
        public string? Number { get; set; }
        public string? Neighborhood { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
