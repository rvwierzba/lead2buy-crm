namespace Lead2Buy.API.DTOs.Sources
{
    public class LeadSourceUpdateDto
    {
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}
