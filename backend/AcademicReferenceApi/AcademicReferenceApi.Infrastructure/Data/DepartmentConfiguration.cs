using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AcademicReferenceApi.Domain.Entities;

namespace AcademicReferenceApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the Department entity.
/// Configures the mapping between the Department entity and the department database table.
/// </summary>
public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    /// <summary>
    /// Configures the Department entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder for Department.</param>
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        // Table mapping
        builder.ToTable("department");

        // Primary key
        builder.HasKey(d => d.Id);

        // Column configurations
        builder.Property(d => d.Id)
            .HasColumnName("id")
            .HasColumnType("int(11)")
            .IsRequired();

        builder.Property(d => d.DepartmentName)
            .HasColumnName("department")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(d => d.CreationDate)
            .HasColumnName("creationDate")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()");

        // Index for department name for faster lookups
        builder.HasIndex(d => d.DepartmentName)
            .HasDatabaseName("IX_Department_DepartmentName");
    }
}