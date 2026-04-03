using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Domain.Entities;
using System;

namespace StudentManagementApi.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseEnroll> CourseEnrolls { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Level> Levels { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<UserLog> UserLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table mappings
            modelBuilder.Entity<Course>().ToTable("course");
            modelBuilder.Entity<CourseEnroll>().ToTable("courseenrolls");
            modelBuilder.Entity<Department>().ToTable("department");
            modelBuilder.Entity<Level>().ToTable("level");
            modelBuilder.Entity<Semester>().ToTable("semester");
            modelBuilder.Entity<Session>().ToTable("session");
            modelBuilder.Entity<Student>().ToTable("students");
            modelBuilder.Entity<UserLog>().ToTable("userlog");

            // Primary key configurations
            modelBuilder.Entity<Student>()
                .HasKey(s => s.StudentRegno);

            modelBuilder.Entity<Course>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<CourseEnroll>()
                .HasKey(ce => ce.Id);

            modelBuilder.Entity<Department>()
                .HasKey(d => d.Id);

            modelBuilder.Entity<Level>()
                .HasKey(l => l.Id);

            modelBuilder.Entity<Semester>()
                .HasKey(s => s.Id);

            modelBuilder.Entity<Session>()
                .HasKey(s => s.Id);

            modelBuilder.Entity<UserLog>()
                .HasKey(ul => ul.Id);

            // Column type configurations
            modelBuilder.Entity<Student>()
                .Property(s => s.Cgpa)
                .HasColumnType("decimal(10,2)");

            // Relationships
            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.Student)
                .WithMany(s => s.CourseEnrolls)
                .HasForeignKey(ce => ce.StudentRegno)
                .HasPrincipalKey(s => s.StudentRegno);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.SessionNavigation)
                .WithMany(s => s.CourseEnrolls)
                .HasForeignKey(ce => ce.Session)
                .HasPrincipalKey(s => s.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.DepartmentNavigation)
                .WithMany(d => d.CourseEnrolls)
                .HasForeignKey(ce => ce.Department)
                .HasPrincipalKey(d => d.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.LevelNavigation)
                .WithMany(l => l.CourseEnrolls)
                .HasForeignKey(ce => ce.Level)
                .HasPrincipalKey(l => l.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.SemesterNavigation)
                .WithMany(s => s.CourseEnrolls)
                .HasForeignKey(ce => ce.Semester)
                .HasPrincipalKey(s => s.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.CourseNavigation)
                .WithMany(c => c.CourseEnrolls)
                .HasForeignKey(ce => ce.Course)
                .HasPrincipalKey(c => c.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
