using System;


namespace Lead2Buy.API.DTOs.BI
{
    /// <summary>
    /// Performance de uma equipe.
    /// </summary>
    public class TeamPerformanceDto
    {
        public string Team { get; set; } = string.Empty;
        public int Count { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int CompletedTasks { get; set; }
        public int LeadsHandled { get; set; }
    }
}
