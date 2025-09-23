using HmctsTaskManager.DAL.Enum;
using System.ComponentModel.DataAnnotations;

namespace HmctsTaskManager.DAL.Models
{
    public class TaskEntity
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string? Description { get; set; }
        
        [Required]
        public TaskState Status { get; set; } = TaskState.Pending;
        
        [Required]
        public DateTime DueDateTime { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
