using System;

namespace Lead2Buy.API.DTOs.Funnel
{
    public class UpdateFunnelStageDto
    {
        public string Name { get; set; } = string.Empty;
        public Guid Order { get; set; }
    }
}
