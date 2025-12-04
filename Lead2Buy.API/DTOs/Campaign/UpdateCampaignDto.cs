using System;


namespace Lead2Buy.API.DTOs.Campaign
{
    public class UpdateCampaignDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Source { get; set; }   // pode ser nulo
        public DateTime? StartDate { get; set; }   // nullable
        public DateTime? EndDate { get; set; }     // nullable
    }
}
