using System;

namespace Lead2Buy.API.DTOs.Dashboard
{
    public class LeadsByResponsibleDto
    {
        public Guid? ResponsibleUserId { get; set; }
        public string ResponsibleName { get; set; } = null!;
        public int Count { get; set; }
    }
}
