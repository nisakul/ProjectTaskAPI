namespace ProjectTaskAPI.Models
{
    public class ProjectTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "ToDo";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? DueDate { get; set; }

        public bool Ok { get; set; } = true;

        public int ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}