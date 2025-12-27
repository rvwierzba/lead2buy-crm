using Lead2Buy.API.Enums;

namespace Lead2Buy.API.DTOs.Dashboard
{
    public class LeadsByTemperatureDto
    {
        public LeadTemperature Temperature { get; set; }
        public int Count { get; set; }
    }
}
