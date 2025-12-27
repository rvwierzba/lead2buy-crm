using Lead2Buy.API.Enums;

namespace Lead2Buy.API.DTOs.Goals
{
    public class GoalDto
    {
        public Guid? UserId { get; set; }
        public GoalType Type { get; set; }
        public string Period { get; set; } = "";
        public int Leads { get; set; }
        public int Opportunities { get; set; }
        public int Converted { get; set; }
        public decimal Revenue { get; set; }
        public decimal ConversionRate { get; set; }
    }
}
