using System;

namespace Lead2Buy.API.DTOs.Funnel
{
    public class CreateFunnelStageDto
    {
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}
