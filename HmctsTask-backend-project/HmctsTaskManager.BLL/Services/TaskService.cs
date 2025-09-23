using HmctsTaskManager.BLL.Interfaces;
using HmctsTaskManager.DAL.DTOs;
using HmctsTaskManager.DAL.Enum;
using HmctsTaskManager.DAL.Interfaces;
using HmctsTaskManager.DAL.Models;

namespace HmctsTaskManager.BLL.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            if (string.IsNullOrWhiteSpace(createTaskDto.Title))
            {
                throw new ArgumentException("Task title is required.", nameof(createTaskDto.Title));
            }

            if (createTaskDto.DueDateTime <= DateTime.UtcNow)
            {
                throw new ArgumentException("Due date must be in the future.", nameof(createTaskDto.DueDateTime));
            }

            var taskEntity = new TaskEntity
            {
                Title = createTaskDto.Title.Trim(),
                Description = createTaskDto.Description?.Trim(),
                DueDateTime = createTaskDto.DueDateTime,
                Status = TaskState.Pending
            };

            var createdTask = await _taskRepository.CreateTaskAsync(taskEntity);
            return MapToDto(createdTask);
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Task ID must be greater than zero.", nameof(id));
            }

            var task = await _taskRepository.GetTaskByIdAsync(id);
            return task != null ? MapToDto(task) : null;
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _taskRepository.GetAllTasksAsync();
            return tasks.Select(MapToDto);
        }

        public async Task<TaskDto?> UpdateTaskStatusAsync(int id, TaskState status)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Task ID must be greater than zero.", nameof(id));
            }

            if (!Enum.IsDefined(typeof(TaskState), status))
            {
                throw new ArgumentException("Invalid task status.", nameof(status));
            }

            var updatedTask = await _taskRepository.UpdateTaskStatusAsync(id, status);
            return updatedTask != null ? MapToDto(updatedTask) : null;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Task ID must be greater than zero.", nameof(id));
            }

            return await _taskRepository.DeleteTaskAsync(id);
        }

        private static TaskDto MapToDto(TaskEntity taskEntity)
        {
            return new TaskDto
            {
                Id = taskEntity.Id,
                Title = taskEntity.Title,
                Description = taskEntity.Description,
                Status = taskEntity.Status,
                DueDateTime = taskEntity.DueDateTime,
                CreatedAt = taskEntity.CreatedAt,
                UpdatedAt = taskEntity.UpdatedAt
            };
        }
    }
}
