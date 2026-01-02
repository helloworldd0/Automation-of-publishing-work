using Automation_of_publishing_work.Server.Data;
using Automation_of_publishing_work.Server.Models;
using Automation_of_publishing_work.Server.Utils;
using Microsoft.EntityFrameworkCore;

namespace Automation_of_publishing_work.Server.Services
{
    public class AuthorizationService
    {
        private readonly PublishingDBContext context;

        public AuthorizationService(PublishingDBContext context)
        {
            this.context = context;
        }

        public async Task<User?> RegisterAsync(string firstName, string lastName, string patronymic, string login, string password, UserRole role)
        {
            if (await context.Users.AnyAsync(u => u.Login == login))
            {
                return null;
            }

            var hashedPassword = PasswordHasher.HashPassword(password);

            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Patronymic = patronymic,
                Login = login,
                PasswordHash = hashedPassword,
                Role = role
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> LoginAsync(string login, string password)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Login == login);
            if (user == null || user.PasswordHash == null) return null;

            bool valid = PasswordHasher.VerifyHashedPassword(user.PasswordHash, password);
            return valid ? user : null;
        }

    }
}
