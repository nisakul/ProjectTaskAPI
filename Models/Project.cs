namespace ProjectTaskAPI.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool Ok { get; set; } = true;

        public int UserId { get; set; }
        public User? User { get; set; }

        public List<ProjectTask> Tasks { get; set; } = new();
    }
}