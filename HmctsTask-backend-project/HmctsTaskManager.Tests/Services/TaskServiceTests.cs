using FluentAssertions;
using HmctsTaskManager.BLL.Services;
using HmctsTaskManager.DAL.DTOs;
using HmctsTaskManager.DAL.Interfaces;
using HmctsTaskManager.DAL.Models;
using Moq;
using HmctsTaskManager.DAL.Enum;

namespace HmctsTaskManager.Tests.Services
{
    public class TaskServiceTests
    {
        private readonly Mock<ITaskRepository> _repoMock = new();
        private readonly TaskService _service;

        public TaskServiceTests()
        {
            _service = new TaskService(_repoMock.Object);
        }

        [Fact]
        public async Task CreateTaskAsync_WithValidInput_ShouldReturnTaskDto()
        {
            // Arrange
            var create = new CreateTaskDto
            {
                Title = "My Task",
                Description = "Desc",
                DueDateTime = DateTime.UtcNow.AddHours(1)
            };

            _repoMock
                .Setup(r => r.CreateTaskAsync(It.IsAny<TaskEntity>()))
                .ReturnsAsync((TaskEntity e) => { e.Id = 1; return e; });

            // Act
            var result = await _service.CreateTaskAsync(create);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.Title.Should().Be("My Task");
            _repoMock.Verify(r => r.CreateTaskAsync(It.IsAny<TaskEntity>()), Times.Once);
        }

        [Fact]
        public async Task CreateTaskAsync_WithEmptyTitle_ShouldThrow()
        {
            var create = new CreateTaskDto { Title = " ", DueDateTime = DateTime.UtcNow.AddHours(1) };
            var act = async () => await _service.CreateTaskAsync(create);
            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*Task title is required*");
        }

        [Fact]
        public async Task CreateTaskAsync_WithPastDue_ShouldThrow()
        {
            var create = new CreateTaskDto { Title = "A", DueDateTime = DateTime.UtcNow.AddMinutes(-1) };
            var act = async () => await _service.CreateTaskAsync(create);
            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*Due date must be in the future*");
        }

        [Fact]
        public async Task UpdateTaskStatusAsync_WithValidData_ShouldReturnUpdatedDto()
        {
            // Arrange
            var updated = new TaskEntity { Id = 5, Title = "T", Status = TaskState.InProgress, DueDateTime = DateTime.UtcNow.AddDays(1) };
            _repoMock.Setup(r => r.UpdateTaskStatusAsync(5, TaskState.InProgress)).ReturnsAsync(updated);

            // Act
            var result = await _service.UpdateTaskStatusAsync(5, TaskState.InProgress);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(5);
            result.Status.Should().Be(TaskState.InProgress);
        }

        [Fact]
        public async Task GetAllTasksAsync_ShouldMapEntitiesToDtos()
        {
            _repoMock.Setup(r => r.GetAllTasksAsync()).ReturnsAsync(new[]
            {
                new TaskEntity { Id = 1, Title = "A", DueDateTime = DateTime.UtcNow.AddDays(1), Status = TaskState.Pending },
                new TaskEntity { Id = 2, Title = "B", DueDateTime = DateTime.UtcNow.AddDays(2), Status = TaskState.Completed }
            });

            var result = await _service.GetAllTasksAsync();
            result.Should().HaveCount(2);
            result.Select(x => x.Id).Should().Contain(new[] {1,2});
        }
    }
}
