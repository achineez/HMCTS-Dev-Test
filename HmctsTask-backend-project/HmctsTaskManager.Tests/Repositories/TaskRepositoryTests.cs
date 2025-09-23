using FluentAssertions;
using HmctsTaskManager.DAL.Enum;
using HmctsTaskManager.DAL.Models;
using HmctsTaskManager.DAL.Repositories;

namespace HmctsTaskManager.Tests.Repositories
{
    public class TaskRepositoryTests
    {
        [Fact]
        public async Task Create_Then_GetById_ShouldReturnSame()
        {
            var repo = new TaskRepository();
            var toCreate = new TaskEntity
            {
                Title = "Repo Test",
                Description = "D",
                DueDateTime = DateTime.UtcNow.AddHours(2),
                Status = TaskState.Pending
            };

            var created = await repo.CreateTaskAsync(toCreate);
            created.Id.Should().BeGreaterThan(0);

            var fetched = await repo.GetTaskByIdAsync(created.Id);
            fetched.Should().NotBeNull();
            fetched!.Title.Should().Be("Repo Test");
        }

        [Fact]
        public async Task GetAll_ShouldReturnInsertedItems()
        {
            var repo = new TaskRepository();
            await repo.CreateTaskAsync(new TaskEntity { Title = "A", DueDateTime = DateTime.UtcNow.AddDays(1) });
            await repo.CreateTaskAsync(new TaskEntity { Title = "B", DueDateTime = DateTime.UtcNow.AddDays(2) });

            var all = await repo.GetAllTasksAsync();
            all.Should().HaveCount(2);
            all.Select(x => x.Title).Should().Contain(new[] { "A", "B" });
        }

        [Fact]
        public async Task UpdateStatus_ShouldChangeStatus()
        {
            var repo = new TaskRepository();
            var created = await repo.CreateTaskAsync(new TaskEntity { Title = "A", DueDateTime = DateTime.UtcNow.AddDays(1) });

            var updated = await repo.UpdateTaskStatusAsync(created.Id, TaskState.Completed);
            updated.Should().NotBeNull();
            updated!.Status.Should().Be(TaskState.Completed);
        }

        [Fact]
        public async Task Delete_ShouldRemove()
        {
            var repo = new TaskRepository();
            var created = await repo.CreateTaskAsync(new TaskEntity { Title = "A", DueDateTime = DateTime.UtcNow.AddDays(1) });

            var ok = await repo.DeleteTaskAsync(created.Id);
            ok.Should().BeTrue();

            var fetched = await repo.GetTaskByIdAsync(created.Id);
            fetched.Should().BeNull();
        }
    }
}
