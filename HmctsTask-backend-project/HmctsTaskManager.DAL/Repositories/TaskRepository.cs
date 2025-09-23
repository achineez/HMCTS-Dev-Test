using HmctsTaskManager.DAL.Enum;
using HmctsTaskManager.DAL.Interfaces;
using HmctsTaskManager.DAL.Models;

namespace HmctsTaskManager.DAL.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly List<TaskEntity> _tasks;
        private int _nextId;

        public TaskRepository()
        {
            _tasks = new List<TaskEntity>();
            _nextId = 1;
        }

        public Task<TaskEntity> CreateTaskAsync(TaskEntity task)
        {
            task.Id = _nextId++;
            task.CreatedAt = DateTime.UtcNow;
            task.UpdatedAt = DateTime.UtcNow;
            _tasks.Add(task);
            return Task.FromResult(task);
        }

        public Task<TaskEntity?> GetTaskByIdAsync(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(task);
        }

        public Task<IEnumerable<TaskEntity>> GetAllTasksAsync()
        {
            return Task.FromResult<IEnumerable<TaskEntity>>(_tasks.ToList());
        }

        public Task<TaskEntity?> UpdateTaskStatusAsync(int id, TaskState status)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.Status = status;
                task.UpdatedAt = DateTime.UtcNow;
            }
            return Task.FromResult(task);
        }

        public Task<bool> DeleteTaskAsync(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                _tasks.Remove(task);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> TaskExistsAsync(int id)
        {
            var exists = _tasks.Any(t => t.Id == id);
            return Task.FromResult(exists);
        }
    }
}
