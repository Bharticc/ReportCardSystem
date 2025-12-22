using Microsoft.EntityFrameworkCore;
using ReportCardSystem.Models;

namespace ReportCardSystem.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
         : base(options)
        {
        }

        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Subject> Subjects { get; set; }
        public virtual DbSet<Mark> Marks { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Students
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasIndex(e => e.RollNo).IsUnique();
            });

            // Subjects
            modelBuilder.Entity<Subject>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
            });

            // Marks
            modelBuilder.Entity<Mark>(entity =>
            {
                entity.HasOne(d => d.Student)
                      .WithMany(p => p.Marks)
                      .HasForeignKey(d => d.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Subject)
                      .WithMany(p => p.Marks)
                      .HasForeignKey(d => d.SubjectId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.StudentId, e.SubjectId, e.ExamType })
                      .IsUnique();
            });

            // Users
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Username).IsUnique();

                entity.HasOne(d => d.Student)
                      .WithMany(p => p.Users)
                      .HasForeignKey(d => d.StudentId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}

