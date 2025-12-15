using System;

namespace Lead2Buy.API.DTOs.Funnel
{
    public class FunnelStageDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}
