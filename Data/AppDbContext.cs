using Microsoft.EntityFrameworkCore;
using To_Do.Models;

namespace To_Do.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<TheTask> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.Tasks)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.UserID)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Islam Hossam",
                    Email = "Islam@gmail.com",
                    Password = "123456",
                    Role = UserRoles.Admin,
                    CreatedAt = new DateTime(2025,11,11),
                },
                new User
                {
                    Id = 2,
                    Name = "Mohamed",
                    Email = "Mohamed@gmail.com",
                    Password = "123456",
                    Role = UserRoles.User,
                    CreatedAt = new DateTime(2025, 11, 11),
                }
            );

            modelBuilder.Entity<TheTask>().HasData(
                new TheTask
                {
                    Id = 1,
                    Title = "Setup project",
                    Description = "Initialize the ASP.NET Core Web API project.",
                    DueDate = new DateTime(2025, 11, 20),
                    IsCompleted = false,
                    Priority = TaskPriorities.Low,
                    CreatedAt = new DateTime(2025, 11, 11),
                    UserID = 1
                },
                new TheTask
                {
                    Id = 2,
                    Title = "Design database schema",
                    Description = "Create and review the database schema.",
                    DueDate = new DateTime(2025, 11, 20),
                    IsCompleted = false,
                    Priority = TaskPriorities.Medium,
                    CreatedAt = new DateTime(2025, 11, 11),
                    UserID = 2
                },
                new TheTask
                {
                    Id = 3,
                    Title = "Design mobile application",
                    Description = "Create and review the mobile application.",
                    DueDate = new DateTime(2025, 11, 20),
                    IsCompleted = false,
                    Priority = TaskPriorities.High,
                    CreatedAt = new DateTime(2025, 11, 11),
                    UserID = 2
                }
            );
        }
    }
}
