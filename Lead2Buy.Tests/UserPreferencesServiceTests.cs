using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.User;
using Lead2Buy.API.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class UserPreferencesServiceTests
{
    private AppDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task SaveAsync_CreatesNewPreferences()
    {
        var db = GetDbContext();
        var service = new UserPreferencesService(db);

        var dto = new UserPreferencesDto
        {
            UserId = "user123",
            ActiveWidgets = new() { "Dashboard", "Reports" }
        };

        await service.SaveAsync(dto);

        var result = await service.GetAsync("user123");
        Assert.NotNull(result);
        Assert.Equal(2, result!.ActiveWidgets.Count);
    }

    [Fact]
    public async Task SaveAsync_UpdatesExistingPreferences()
    {
        var db = GetDbContext();
        var service = new UserPreferencesService(db);

        await service.SaveAsync(new UserPreferencesDto
        {
            UserId = "user123",
            ActiveWidgets = new() { "A" }
        });

        await service.SaveAsync(new UserPreferencesDto
        {
            UserId = "user123",
            ActiveWidgets = new() { "A", "B" }
        });

        var result = await service.GetAsync("user123");
        Assert.Equal(2, result!.ActiveWidgets.Count);
    }

    [Fact]
    public async Task DeleteAsync_RemovesPreferences()
    {
        var db = GetDbContext();
        var service = new UserPreferencesService(db);

        await service.SaveAsync(new UserPreferencesDto
        {
            UserId = "user123",
            ActiveWidgets = new() { "Dashboard" }
        });

        await service.DeleteAsync("user123");

        var result = await service.GetAsync("user123");
        Assert.Null(result);
    }
}
