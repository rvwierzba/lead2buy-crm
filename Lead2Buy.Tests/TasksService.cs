using Lead2Buy.API.Data;
using Lead2Buy.API.Models;
using Lead2Buy.API.Services;
using Lead2Buy.API.DTOs.Task;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class TasksServiceTests
{
    private readonly AppDbContext _db;
    private readonly TaskService _service;
    private readonly Guid _userId = Guid.NewGuid();

    public TasksServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("TasksServiceTests")
            .Options;

        _db = new AppDbContext(options);
        _service = new TaskService(_db);
    }

    [Fact]
    public async Task CreateTask_ShouldPersistTask()
    {
        var dto = new CreateTaskDto
        {
            Title = "Follow up",
            Description = "Call client",
            DueDate = DateTime.UtcNow.AddDays(1),
            ContactId = Guid.NewGuid()
        };

        var result = await _service.CreateTaskAsync(_userId, dto);

        Assert.NotNull(result);
        Assert.Equal("Follow up", result.Title);
        Assert.False(result.IsCompleted);
    }
}
