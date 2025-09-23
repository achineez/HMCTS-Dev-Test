using HmctsTaskManager.DAL.Enum;
using HmctsTaskManager.DAL.Models;

namespace HmctsTaskManager.DAL.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskEntity> CreateTaskAsync(TaskEntity task);
        Task<TaskEntity?> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskEntity>> GetAllTasksAsync();
        Task<TaskEntity?> UpdateTaskStatusAsync(int id, TaskState status);
        Task<bool> DeleteTaskAsync(int id);
        Task<bool> TaskExistsAsync(int id);
    }
}
