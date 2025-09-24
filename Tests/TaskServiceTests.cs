using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;
using TaskManagerAPI.Models.DTOs;
using TaskManagerAPI.Services;
using Xunit;

namespace TaskManagerAPI.Tests
{
    public class TaskServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly TaskService _taskService;

        public TaskServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _taskService = new TaskService(_context);

            // Seed test data
            SeedTestData();
        }

        private void SeedTestData()
        {
            var user = new User
            {
                Id = 1,
                Email = "test@example.com",
                Password = "hashedpassword",
                FirstName = "John",
                LastName = "Doe",
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);

            var tasks = new List<Models.Task>
            {
                new Models.Task
                {
                    Id = 1,
                    Title = "Test Task 1",
                    Description = "Description 1",
                    Status = Models.TaskStatus.Pending,
                    DueDate = DateTime.UtcNow.AddDays(1),
                    UserId = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new Models.Task
                {
                    Id = 2,
                    Title = "Test Task 2",
                    Description = "Description 2",
                    Status = Models.TaskStatus.Done,
                    DueDate = DateTime.UtcNow.AddDays(2),
                    UserId = 1,
                    CreatedAt = DateTime.UtcNow
                }
            };

            _context.Tasks.AddRange(tasks);
            _context.SaveChanges();
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTasksAsync_ReturnsUserTasks()
        {
            // Act
            var result = await _taskService.GetTasksAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTasksAsync_WithStatusFilter_ReturnsFilteredTasks()
        {
            // Arrange
            var filter = new TaskFilterDto { Status = Models.TaskStatus.Done };

            // Act
            var result = await _taskService.GetTasksAsync(1, filter);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal(Models.TaskStatus.Done, result.First().Status);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTaskByIdAsync_ValidId_ReturnsTask()
        {
            // Act
            var result = await _taskService.GetTaskByIdAsync(1, 1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task 1", result.Title);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTaskByIdAsync_InvalidId_ReturnsNull()
        {
            // Act
            var result = await _taskService.GetTaskByIdAsync(999, 1);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async System.Threading.Tasks.Task CreateTaskAsync_ValidData_ReturnsCreatedTask()
        {
            // Arrange
            var createDto = new TaskCreateDto
            {
                Title = "New Task",
                Description = "New Description",
                DueDate = DateTime.UtcNow.AddDays(3)
            };

            // Act
            var result = await _taskService.CreateTaskAsync(createDto, 1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("New Task", result.Title);
            Assert.Equal("New Description", result.Description);
            Assert.Equal(Models.TaskStatus.Pending, result.Status);
        }

        [Fact]
        public async System.Threading.Tasks.Task UpdateTaskAsync_ValidData_ReturnsUpdatedTask()
        {
            // Arrange
            var updateDto = new TaskUpdateDto
            {
                Title = "Updated Task",
                Status = Models.TaskStatus.InProgress
            };

            // Act
            var result = await _taskService.UpdateTaskAsync(1, updateDto, 1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Task", result.Title);
            Assert.Equal(Models.TaskStatus.InProgress, result.Status);
        }

        [Fact]
        public async System.Threading.Tasks.Task UpdateTaskAsync_InvalidId_ReturnsNull()
        {
            // Arrange
            var updateDto = new TaskUpdateDto
            {
                Title = "Updated Task"
            };

            // Act
            var result = await _taskService.UpdateTaskAsync(999, updateDto, 1);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteTaskAsync_ValidId_ReturnsTrue()
        {
            // Act
            var result = await _taskService.DeleteTaskAsync(1, 1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteTaskAsync_InvalidId_ReturnsFalse()
        {
            // Act
            var result = await _taskService.DeleteTaskAsync(999, 1);

            // Assert
            Assert.False(result);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
