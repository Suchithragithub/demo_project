using Microsoft.EntityFrameworkCore;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Infrastructure.Data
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

            // Primary key configurations
            modelBuilder.Entity<Course>().HasKey(c => c.Id);
            modelBuilder.Entity<CourseEnroll>().HasKey(ce => ce.Id);
            modelBuilder.Entity<Department>().HasKey(d => d.Id);
            modelBuilder.Entity<Level>().HasKey(l => l.Id);
            modelBuilder.Entity<Semester>().HasKey(s => s.Id);
            modelBuilder.Entity<Session>().HasKey(s => s.Id);
            modelBuilder.Entity<Student>().HasKey(s => s.StudentRegno);

            // Relationships
            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.Student)
                .WithMany(s => s.CourseEnrolls)
                .HasForeignKey(ce => ce.StudentRegno)
                .HasPrincipalKey(s => s.StudentRegno);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.SessionNavigation)
                .WithMany(s => s.CourseEnrolls)
                .HasForeignKey(ce => ce.Session);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.DepartmentNavigation)
                .WithMany(d => d.CourseEnrolls)
                .HasForeignKey(ce => ce.Department);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.LevelNavigation)
                .WithMany(l => l.CourseEnrolls)
                .HasForeignKey(ce => ce.Level);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.SemesterNavigation)
                .WithMany(s => s.CourseEnrolls)
                .HasForeignKey(ce => ce.Semester);

            modelBuilder.Entity<CourseEnroll>()
                .HasOne(ce => ce.CourseNavigation)
                .WithMany(c => c.CourseEnrolls)
                .HasForeignKey(ce => ce.Course);
        }
    }
}
