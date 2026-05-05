using TaskManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace TaskManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
    {

    }

    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskSubmission> Submissions => Set<TaskSubmission>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Name).IsRequired().HasMaxLength(150);
            e.Property(u => u.Role).IsRequired().HasMaxLength(20);
        });

        model.Entity<TaskItem>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Title).IsRequired().HasMaxLength(200);
            e.Property(t => t.Type).HasConversion<string>();
            e.Property(t => t.Status).HasConversion<string>();

            e.HasOne(t => t.Staff)
             .WithMany(u => u.CreatedTasks)
             .HasForeignKey(t => t.StaffId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.Student)
             .WithMany(u => u.AssignedTasks)
             .HasForeignKey(t => t.StudentId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        model.Entity<TaskSubmission>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Content).IsRequired();

            e.HasOne(s => s.Task)
             .WithMany(t => t.Submissions)
             .HasForeignKey(s => s.TaskId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(s => s.Student)
             .WithMany(u => u.Submissions)
             .HasForeignKey(s => s.StudentId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}