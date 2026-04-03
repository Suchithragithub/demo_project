using System;
using Microsoft.EntityFrameworkCore;
using CourseManagementApi.Domain.Entities;

namespace CourseManagementApi.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table mappings
            modelBuilder.Entity<Course>().ToTable("course");

            // Primary key configurations
            modelBuilder.Entity<Course>().HasKey(c => c.Id);

            // Column type configurations
            // No decimal columns in Course entity

            // Relationships
            // No relationships to configure for Course entity in this microservice
        }
    }
}
