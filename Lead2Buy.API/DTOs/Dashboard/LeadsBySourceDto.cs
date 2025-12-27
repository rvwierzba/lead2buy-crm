using System;

namespace Lead2Buy.API.DTOs.Dashboard
{
    public class LeadsBySourceDto
    {
        public Guid? SourceId { get; set; }
        public string SourceName { get; set; } = null!;
        public int Count { get; set; }
    }
}
