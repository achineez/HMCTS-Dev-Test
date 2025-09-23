using HmctsTaskManager.DAL.Enum;
using HmctsTaskManager.DAL.Models;

namespace HmctsTaskManager.DAL.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskState Status { get; set; }
        public DateTime DueDateTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    
    //public class CreateTaskDto
    //{
    //    public string Title { get; set; } = string.Empty;
    //    public string? Description { get; set; }
    //    public DateTime DueDateTime { get; set; }
    //}
    
    //public class UpdateTaskStatusDto
    //{
    //    public TaskState Status { get; set; }
    //}
}
