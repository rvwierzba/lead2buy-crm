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
        // Arrange
        var dto = new CreateTaskDto
        {
            Title = "Título de teste",
            Description = "Descrição de teste",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1),
            ContactId = Guid.NewGuid()
        };

        // Act
        var result = await _service.CreateTaskAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(dto.ContactId, result.ContactId);
    }

    [Fact]
    public async Task UpdateTask_ShouldModifyExistingTask()
    {
        // Arrange
        var dto = new CreateTaskDto
        {
            Title = "Original",
            Description = "Desc original",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1),
            ContactId = Guid.NewGuid()
        };
        var task = await _service.CreateTaskAsync(dto);

        var updateDto = new UpdateTaskDto
        {
            Title = "Atualizado",
            Description = "Nova descrição",
            Status = "Completed",
            DueDate = DateTime.UtcNow.AddDays(2),
            IsCompleted = true
        };

        // Act
        var updated = await _service.UpdateTaskAsync(task.Id, updateDto);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("Atualizado", updated.Title);
        Assert.Equal("Nova descrição", updated.Description);
        Assert.Equal("Completed", updated.Status);
        Assert.True(updated.IsCompleted);
    }

    [Fact]
    public async Task DeleteTask_ShouldRemoveTask()
    {
        // Arrange
        var dto = new CreateTaskDto
        {
            Title = "Para deletar",
            Description = "Será removida",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1),
            ContactId = Guid.NewGuid()
        };
        var task = await _service.CreateTaskAsync(dto);

        // Act
        var deleted = await _service.DeleteTaskAsync(task.Id);
        var fetched = await _service.GetTaskByIdAsync(task.Id);

        // Assert
        Assert.True(deleted);
        Assert.Null(fetched);
    }

    [Fact]
    public async Task GetTasks_ShouldReturnFilteredTasks()
    {
        // Arrange
        var contactId = Guid.NewGuid();

        await _service.CreateTaskAsync(new CreateTaskDto
        {
            Title = "Task 1",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(1),
            ContactId = contactId
        });

        await _service.CreateTaskAsync(new CreateTaskDto
        {
            Title = "Task 2",
            Status = "Completed",
            DueDate = DateTime.UtcNow.AddDays(2),
            ContactId = contactId
        });

        // Act
        var pendingTasks = await _service.GetTasksAsync(contactId, "Pending");
        var completedTasks = await _service.GetTasksAsync(contactId, "Completed");

        // Assert
        Assert.Single(pendingTasks);
        Assert.Equal("Pending", pendingTasks[0].Status);

        Assert.Single(completedTasks);
        Assert.Equal("Completed", completedTasks[0].Status);
    }
}
