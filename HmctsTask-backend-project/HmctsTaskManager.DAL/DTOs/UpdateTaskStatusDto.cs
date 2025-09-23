using HmctsTaskManager.DAL.Enum;
using HmctsTaskManager.DAL.Models;

namespace HmctsTaskManager.DAL.DTOs
{
    public class UpdateTaskStatusDto
    {
        public TaskState Status { get; set; }
    }
}
