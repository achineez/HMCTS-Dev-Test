using HmctsTaskManager.DAL.DTOs;
using HmctsTaskManager.DAL.Enum;
using HmctsTaskManager.DAL.Models;

namespace HmctsTaskManager.BLL.Interfaces
{
    public interface ITaskService
    {
        Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto);
        Task<TaskDto?> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<TaskDto?> UpdateTaskStatusAsync(int id, TaskState status);
        Task<bool> DeleteTaskAsync(int id);
    }
}
