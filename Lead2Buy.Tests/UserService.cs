using Lead2Buy.API.Data;
using Lead2Buy.API.Models;
using Lead2Buy.API.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class UserServiceTests
{
    private readonly AppDbContext _db;
    private readonly UserService _service;

    public UserServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "UserServiceTests")
            .Options;

        _db = new AppDbContext(options);
        _service = new UserService(_db);
    }

    [Fact]
    public async Task CreateUser_ShouldAddUser()
    {
        var user = new User { Id = Guid.NewGuid(), Name = "Rafael", Email = "rafa@test.com", PasswordHash = "123", IsAdmin = false };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var result = await _service.GetUserByIdAsync(user.Id);

        Assert.NotNull(result);
        Assert.Equal("Rafael", result.Name);
    }
}
