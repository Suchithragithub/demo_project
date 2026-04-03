using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagementApi.Domain.Entities;

namespace StudentManagementApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the Student entity.
/// Configures the mapping between the Student entity and the students database table.
/// </summary>
public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    /// <summary>
    /// Configures the Student entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder for Student.</param>
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        // Table mapping
        builder.ToTable("students");

        // Primary key
        builder.HasKey(s => s.StudentRegno);

        // StudentRegno configuration
        builder.Property(s => s.StudentRegno)
            .HasColumnName("StudentRegno")
            .HasMaxLength(255)
            .IsRequired();

        // StudentPhoto configuration
        builder.Property(s => s.StudentPhoto)
            .HasColumnName("studentPhoto")
            .HasMaxLength(255)
            .IsRequired(false);

        // Password configuration
        builder.Property(s => s.Password)
            .HasColumnName("password")
            .HasMaxLength(255)
            .IsRequired(false);

        // StudentName configuration
        builder.Property(s => s.StudentName)
            .HasColumnName("studentName")
            .HasMaxLength(255)
            .IsRequired(false);

        // Pincode configuration
        builder.Property(s => s.Pincode)
            .HasColumnName("pincode")
            .HasMaxLength(255)
            .IsRequired(false);

        // Session configuration
        builder.Property(s => s.Session)
            .HasColumnName("session")
            .HasMaxLength(255)
            .IsRequired(false);

        // Department configuration
        builder.Property(s => s.Department)
            .HasColumnName("department")
            .HasMaxLength(255)
            .IsRequired(false);

        // Semester configuration
        builder.Property(s => s.Semester)
            .HasColumnName("semester")
            .HasMaxLength(255)
            .IsRequired(false);

        // CGPA configuration
        builder.Property(s => s.Cgpa)
            .HasColumnName("cgpa")
            .HasColumnType("decimal(10,2)");

        // CreationDate configuration
        builder.Property(s => s.CreationDate)
            .HasColumnName("creationdate")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()");

        // UpdationDate configuration
        builder.Property(s => s.UpdationDate)
            .HasColumnName("updationDate")
            .HasMaxLength(255)
            .IsRequired(false);

        // Indexes
        builder.HasIndex(s => s.StudentRegno)
            .IsUnique();
    }
}