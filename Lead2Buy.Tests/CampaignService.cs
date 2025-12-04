using Lead2Buy.API.Data;
using Lead2Buy.API.Services;
using Lead2Buy.API.DTOs.Campaign;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class CampaignServiceTests
{
    private readonly AppDbContext _db;
    private readonly CampaignService _service;

    public CampaignServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("CampaignServiceTests")
            .Options;

        _db = new AppDbContext(options);
        _service = new CampaignService(_db);
    }

    [Fact]
    public async Task CreateCampaign_ShouldPersistCampaign()
    {
        var dto = new CreateCampaignDto
        {
            Name = "Black Friday",
            Source = "Instagram",
            StartDate = DateTime.UtcNow
        };

        var result = await _service.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal("Black Friday", result.Name);
    }
}
