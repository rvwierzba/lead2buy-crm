namespace Lead2Buy.API.DTOs.Reports
{
    public class SalesByCityDto
    {
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;
        public int Sales { get; set; }
        public decimal Revenue { get; set; }
    }
}
