using System.ComponentModel.DataAnnotations;

namespace Automation_of_publishing_work.Server.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Patronymic { get; set; }
        [Required]
        public string? Login { get; set; }
        [Required]
        public string? PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public List<Order> Orders { get; set; } = new();
        public List<AuthorWork> Works { get; set; } = new();
    }

    public enum UserRole
    {
        Admin,
        Author,
        Client
    }
}
