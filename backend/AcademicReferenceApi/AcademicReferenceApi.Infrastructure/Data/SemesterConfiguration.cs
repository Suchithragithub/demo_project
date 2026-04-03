using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AcademicReferenceApi.Domain.Entities;

namespace AcademicReferenceApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the Semester entity.
/// Configures the mapping between the Semester entity and the semester database table.
/// </summary>
public class SemesterConfiguration : IEntityTypeConfiguration<Semester>
{
    /// <summary>
    /// Configures the Semester entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder for Semester.</param>
    public void Configure(EntityTypeBuilder<Semester> builder)
    {
        // Table mapping
        builder.ToTable("semester");

        // Primary key
        builder.HasKey(s => s.Id);

        // Column configurations
        builder.Property(s => s.Id)
            .HasColumnName("id")
            .HasColumnType("int(11)")
            .IsRequired();

        builder.Property(s => s.SemesterName)
            .HasColumnName("semester")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(s => s.CreationDate)
            .HasColumnName("creationDate")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()");

        builder.Property(s => s.UpdationDate)
            .HasColumnName("updationDate")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        // Index for semester name for faster lookups
        builder.HasIndex(s => s.SemesterName)
            .HasDatabaseName("IX_Semester_SemesterName");
    }
}