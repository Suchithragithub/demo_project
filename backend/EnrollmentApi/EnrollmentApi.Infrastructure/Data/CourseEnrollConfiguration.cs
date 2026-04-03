using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the CourseEnroll entity.
/// Configures the mapping between the CourseEnroll entity and the courseenrolls database table.
/// </summary>
public class CourseEnrollConfiguration : IEntityTypeConfiguration<CourseEnroll>
{
    /// <summary>
    /// Configures the CourseEnroll entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder for CourseEnroll.</param>
    public void Configure(EntityTypeBuilder<CourseEnroll> builder)
    {
        // Table mapping
        builder.ToTable("courseenrolls");

        // Primary key
        builder.HasKey(e => e.Id);

        // Column configurations
        builder.Property(e => e.Id)
            .HasColumnName("id")
            .HasColumnType("int(11)")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.StudentRegno)
            .HasColumnName("studentRegno")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)")
            .IsRequired(false);

        builder.Property(e => e.Pincode)
            .HasColumnName("pincode")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)")
            .IsRequired(false);

        builder.Property(e => e.Session)
            .HasColumnName("session")
            .HasColumnType("int(11)")
            .IsRequired(false);

        builder.Property(e => e.Department)
            .HasColumnName("department")
            .HasColumnType("int(11)")
            .IsRequired(false);

        builder.Property(e => e.Level)
            .HasColumnName("level")
            .HasColumnType("int(11)")
            .IsRequired(false);

        builder.Property(e => e.Semester)
            .HasColumnName("semester")
            .HasColumnType("int(11)")
            .IsRequired(false);

        builder.Property(e => e.Course)
            .HasColumnName("course")
            .HasColumnType("int(11)")
            .IsRequired(false);

        builder.Property(e => e.EnrollDate)
            .HasColumnName("enrollDate")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()")
            .IsRequired(false);

        // Indexes
        builder.HasIndex(e => e.StudentRegno)
            .HasDatabaseName("idx_courseenrolls_studentregno");

        builder.HasIndex(e => e.Course)
            .HasDatabaseName("idx_courseenrolls_course");

        builder.HasIndex(e => new { e.StudentRegno, e.Course, e.Session, e.Semester })
            .HasDatabaseName("idx_courseenrolls_unique_enrollment");

        builder.HasIndex(e => e.EnrollDate)
            .HasDatabaseName("idx_courseenrolls_enrolldate");
    }
}
