using System;

namespace Lead2Buy.API.DTOs.Dashboard
{
    /// <summary>
    /// Representa uma tarefa futura exibida no dashboard.
    /// </summary>
    public class UpcomingTaskDto
    {
        /// <summary>Identificador único da tarefa.</summary>
        public Guid Id { get; set; }

        /// <summary>Título da tarefa.</summary>
        public required string Title { get; set; }

        /// <summary>Data de vencimento da tarefa.</summary>
        public DateTime DueDate { get; set; }

        /// <summary>Nome do contato associado à tarefa.</summary>
        public required string ContactName { get; set; }
    }
}
