using System;


namespace Lead2Buy.API.DTOs.Campaign
{
    public class CampaignDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty; // Ex: Instagram, Google Ads
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}