using System;

namespace Lead2Buy.API.DTOs.BI
{
    /// <summary>
    /// Atividade realizada por um usuário em determinado período.
    /// </summary>
    public class UserActivityDto
    {
        public Guid UserId { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public int Count { get; set; }
        public int TasksCreated { get; set; }
        public int TasksCompleted { get; set; }
    }
}
