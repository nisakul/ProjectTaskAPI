namespace ProjectTaskAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;

        public string Role { get; set; } = "User";

        public bool Ok { get; set; } = true;

        public List<Project> Projects { get; set; } = new();
    }
}