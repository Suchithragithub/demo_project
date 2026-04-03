using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AcademicReferenceApi.Domain.Entities;

namespace AcademicReferenceApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the Level entity.
/// Configures the mapping between the Level entity and the level database table.
/// </summary>
public class LevelConfiguration : IEntityTypeConfiguration<Level>
{
    /// <summary>
    /// Configures the Level entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder for Level.</param>
    public void Configure(EntityTypeBuilder<Level> builder)
    {
        // Table mapping
        builder.ToTable("level");

        // Primary key
        builder.HasKey(l => l.Id);

        // Column configurations
        builder.Property(l => l.Id)
            .HasColumnName("id")
            .HasColumnType("int(11)")
            .IsRequired();

        builder.Property(l => l.LevelName)
            .HasColumnName("level")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(l => l.CreationDate)
            .HasColumnName("creationDate")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()");

        // Index for level name for faster lookups
        builder.HasIndex(l => l.LevelName)
            .HasDatabaseName("IX_Level_LevelName");
    }
}