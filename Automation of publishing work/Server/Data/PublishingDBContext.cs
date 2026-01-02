using Automation_of_publishing_work.Server.Models;
using Automation_of_publishing_work.Server.Utils;
using Microsoft.EntityFrameworkCore;

namespace Automation_of_publishing_work.Server.Data
{
    public class PublishingDBContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<AuthorWork> AuthorWorks { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
       
        public PublishingDBContext(DbContextOptions<PublishingDBContext> options) : base(options) { }
  
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var adminPasswordHash = PasswordHasher.HashPassword("aaa123456");

            modelBuilder.Entity<User>().HasData(new User
            {
                UserId = 1,
                FirstName = "Главный",
                LastName = "Администратор",
                Patronymic = "",
                Login = "admin",
                PasswordHash = adminPasswordHash,
                Role = UserRole.Admin
            });

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AuthorWork>()
                .HasOne(w => w.Author)
                .WithMany(u => u.Works)
                .HasForeignKey(w => w.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Book)
                .WithMany(b => b.Orders)
                .HasForeignKey(o => o.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
