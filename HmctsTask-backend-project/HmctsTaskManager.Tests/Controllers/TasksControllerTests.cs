using FluentAssertions;
using HmctsTaskManager.API.Controllers;
using HmctsTaskManager.BLL.Interfaces;
using HmctsTaskManager.DAL.DTOs;
using HmctsTaskManager.DAL.Enum;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HmctsTaskManager.Tests.Controllers
{
    public class TasksControllerTests
    {
        private readonly Mock<ITaskService> _serviceMock = new();

        [Fact]
        public async Task CreateTask_ShouldReturn_CreatedAt_WithTask()
        {
            // Arrange
            var createDto = new CreateTaskDto { Title = "New", Description = "D", DueDateTime = DateTime.UtcNow.AddHours(2) };
            var returned = new TaskDto { Id = 10, Title = createDto.Title, Description = createDto.Description, DueDateTime = createDto.DueDateTime, Status = TaskState.Pending };
            _serviceMock.Setup(s => s.CreateTaskAsync(createDto)).ReturnsAsync(returned);
            var controller = new TasksController(_serviceMock.Object);

            // Act
            var result = await controller.CreateTask(createDto);

            // Assert
            var created = result.Result as CreatedAtActionResult;
            created.Should().NotBeNull();
            created!.ActionName.Should().Be(nameof(TasksController.GetTaskById));
            created.Value.Should().BeEquivalentTo(returned);
        }

        [Fact]
        public async Task GetTaskById_WhenFound_ShouldReturnOk()
        {
            _serviceMock.Setup(s => s.GetTaskByIdAsync(5)).ReturnsAsync(new TaskDto { Id = 5, Title = "A" });
            var controller = new TasksController(_serviceMock.Object);

            var result = await controller.GetTaskById(5);

            var ok = result.Result as OkObjectResult;
            ok.Should().NotBeNull();
            var dto = ok!.Value as TaskDto;
            dto!.Id.Should().Be(5);
        }

        [Fact]
        public async Task GetTaskById_WhenMissing_ShouldReturnNotFound()
        {
            _serviceMock.Setup(s => s.GetTaskByIdAsync(5)).ReturnsAsync((TaskDto?)null);
            var controller = new TasksController(_serviceMock.Object);

            var result = await controller.GetTaskById(5);
            result.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task GetAllTasks_ShouldReturnOk_WithList()
        {
            _serviceMock.Setup(s => s.GetAllTasksAsync()).ReturnsAsync(new List<TaskDto> { new TaskDto { Id = 1, Title = "A" } });
            var controller = new TasksController(_serviceMock.Object);

            var result = await controller.GetAllTasks();
            var ok = result.Result as OkObjectResult;
            ok.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateTaskStatus_WhenUpdated_ShouldReturnOk()
        {
            var updated = new TaskDto { Id = 3, Title = "T", Status = TaskState.Completed };
            _serviceMock.Setup(s => s.UpdateTaskStatusAsync(3, TaskState.Completed)).ReturnsAsync(updated);
            var controller = new TasksController(_serviceMock.Object);

            var result = await controller.UpdateTaskStatus(3, new UpdateTaskStatusDto { Status = TaskState.Completed });
            var ok = result.Result as OkObjectResult;
            ok.Should().NotBeNull();
            (ok!.Value as TaskDto)!.Status.Should().Be(TaskState.Completed);
        }

        [Fact]
        public async Task DeleteTask_WhenDeleted_ShouldReturnNoContent()
        {
            _serviceMock.Setup(s => s.DeleteTaskAsync(7)).ReturnsAsync(true);
            var controller = new TasksController(_serviceMock.Object);

            var result = await controller.DeleteTask(7);
            result.Should().BeOfType<NoContentResult>();
        }
    }
}
