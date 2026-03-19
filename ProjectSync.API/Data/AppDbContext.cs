using Microsoft.EntityFrameworkCore;
using ProjectSync.API.Models;

namespace ProjectSync.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTask> Tasks { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<TaskLog> TaskLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Project -> Tasks (one-to-many)
            modelBuilder.Entity<ProjectTask>()
                .HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Member -> Tasks (one-to-many, optional)
            modelBuilder.Entity<ProjectTask>()
                .HasOne(t => t.Member)
                .WithMany(m => m.Tasks)
                .HasForeignKey(t => t.AssignedTo)
                .OnDelete(DeleteBehavior.SetNull);

            // Project -> ProjectMembers (one-to-many)
            modelBuilder.Entity<ProjectMember>()
                .HasOne(pm => pm.Project)
                .WithMany(p => p.ProjectMembers)
                .HasForeignKey(pm => pm.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Member -> ProjectMembers (one-to-many)
            modelBuilder.Entity<ProjectMember>()
                .HasOne(pm => pm.Member)
                .WithMany(m => m.ProjectMembers)
                .HasForeignKey(pm => pm.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            // Prevent duplicate member entries per project
            modelBuilder.Entity<ProjectMember>()
                .HasIndex(pm => new { pm.ProjectId, pm.MemberId })
                .IsUnique();

            // Task -> TaskLogs (one-to-many)
            modelBuilder.Entity<TaskLog>()
                .HasOne(l => l.Task)
                .WithMany(t => t.TaskLogs)
                .HasForeignKey(l => l.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            // Member -> TaskLogs (one-to-many)
            modelBuilder.Entity<TaskLog>()
                .HasOne(l => l.Creator)
                .WithMany(m => m.TaskLogs)
                .HasForeignKey(l => l.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Rename enum column to string
            modelBuilder.Entity<ProjectTask>()
                .Property(t => t.Status)
                .HasConversion<string>(); // stores as "Pending", "InProgress", "Completed"

            modelBuilder.Entity<ProjectMember>()
                .Property(pm => pm.Role)
                .HasConversion<string>();
        }
    }
}
