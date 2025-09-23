namespace HmctsTaskManager.DAL.DTOs
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDateTime { get; set; }
    }
}
