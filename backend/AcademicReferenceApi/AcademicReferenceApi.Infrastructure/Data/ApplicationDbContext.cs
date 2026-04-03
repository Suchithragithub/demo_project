using Microsoft.EntityFrameworkCore;
using AcademicReferenceApi.Domain.Entities;

namespace AcademicReferenceApi.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CourseEnroll> CourseEnrolls { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Level> Levels { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Session> Sessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table mappings
            modelBuilder.Entity<CourseEnroll>().ToTable("courseenrolls");
            modelBuilder.Entity<Department>().ToTable("department");
            modelBuilder.Entity<Level>().ToTable("level");
            modelBuilder.Entity<Semester>().ToTable("semester");
            modelBuilder.Entity<Session>().ToTable("session");

            // Primary key configurations
            modelBuilder.Entity<CourseEnroll>().HasKey(ce => ce.Id);
            modelBuilder.Entity<Department>().HasKey(d => d.Id);
            modelBuilder.Entity<Level>().HasKey(l => l.Id);
            modelBuilder.Entity<Semester>().HasKey(s => s.Id);
            modelBuilder.Entity<Session>().HasKey(s => s.Id);

            // Column name mappings for CourseEnroll foreign keys
            modelBuilder.Entity<CourseEnroll>()
                .Property(ce => ce.SessionId)
                .HasColumnName("session");

            modelBuilder.Entity<CourseEnroll>()
                .Property(ce => ce.DepartmentId)
                .HasColumnName("department");

            modelBuilder.Entity<CourseEnroll>()
                .Property(ce => ce.LevelId)
                .HasColumnName("level");

            modelBuilder.Entity<CourseEnroll>()
                .Property(ce => ce.SemesterId)
                .HasColumnName("semester");

            // Relationships
            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.Session)
                .WithMany(s => s.CourseEnrolls)
                .HasForeignKey(ce => ce.SessionId);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.Department)
                .WithMany(d => d.CourseEnrolls)
                .HasForeignKey(ce => ce.DepartmentId);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.Level)
                .WithMany(l => l.CourseEnrolls)
                .HasForeignKey(ce => ce.LevelId);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.Semester)
                .WithMany(s => s.CourseEnrolls)
                .HasForeignKey(ce => ce.SemesterId);
        }
    }
}
