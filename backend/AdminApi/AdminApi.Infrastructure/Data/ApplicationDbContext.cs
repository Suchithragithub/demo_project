using Microsoft.EntityFrameworkCore;
using AdminApi.Domain.Entities;

namespace AdminApi.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<News> News { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table mappings
            modelBuilder.Entity<Admin>().ToTable("admin");
            modelBuilder.Entity<News>().ToTable("news");

            // Primary key configurations
            modelBuilder.Entity<Admin>().HasKey(a => a.Id);
            modelBuilder.Entity<News>().HasKey(n => n.Id);
        }
    }
}
