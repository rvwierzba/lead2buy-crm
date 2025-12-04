using System;

namespace Lead2Buy.API.DTOs.Dashboard
{
    /// <summary>
    /// Representa um contato recente exibido no dashboard.
    /// </summary>
    public class RecentContactDto
    {
        /// <summary>Identificador único do contato.</summary>
        public Guid Id { get; set; }

        /// <summary>Nome do contato.</summary>
        public required string Name { get; set; }

        /// <summary>Email do contato.</summary>
        public required string Email { get; set; }

        /// <summary>Data de criação do contato.</summary>
        public DateTime CreatedAt { get; set; }
    }
}
