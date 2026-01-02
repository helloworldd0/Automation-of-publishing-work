using Automation_of_publishing_work.Server.Models;

namespace Automation_of_publishing_work.Server.DTO.Authorization
{
    public class RegisterDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Patronymic { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; }
        public UserRole Role { get; set; }
    }
}
