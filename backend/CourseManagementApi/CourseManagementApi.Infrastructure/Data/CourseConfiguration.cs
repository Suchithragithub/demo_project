using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CourseManagementApi.Domain.Entities;

namespace CourseManagementApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the Course entity.
/// Configures the mapping between the Course entity and the 'course' database table.
/// </summary>
public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    /// <summary>
    /// Configures the Course entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder for Course.</param>
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        // Table mapping
        builder.ToTable("course");

        // Primary key
        builder.HasKey(c => c.Id);

        // Column configurations
        builder.Property(c => c.Id)
            .HasColumnName("id")
            .HasColumnType("int(11)")
            .IsRequired();

        builder.Property(c => c.CourseCode)
            .HasColumnName("courseCode")
            .HasMaxLength(255)
            .IsRequired(false);

        builder.Property(c => c.CourseName)
            .HasColumnName("courseName")
            .HasMaxLength(255)
            .IsRequired(false);

        builder.Property(c => c.CourseUnit)
            .HasColumnName("courseUnit")
            .HasMaxLength(255)
            .IsRequired(false);

        builder.Property(c => c.NoofSeats)
            .HasColumnName("noofSeats")
            .HasColumnType("int(11)")
            .IsRequired(false);

        builder.Property(c => c.CreationDate)
            .HasColumnName("creationDate")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()")
            .IsRequired(false);

        builder.Property(c => c.UpdationDate)
            .HasColumnName("updationDate")
            .HasMaxLength(255)
            .IsRequired(false);

        // Indexes
        builder.HasIndex(c => c.CourseCode)
            .HasDatabaseName("IX_course_courseCode");

        // Ignore the NoOfSeats property as it's just an alias
        builder.Ignore(c => c.NoOfSeats);
    }
}