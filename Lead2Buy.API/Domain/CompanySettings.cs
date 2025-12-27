namespace Lead2Buy.API.Domain
{
    public class CompanySettings
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Phone { get; set; } = "";

    public string? Cep { get; set; }
    public string? Street { get; set; }
    public string? Number { get; set; }
    public string? Neighborhood { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

}