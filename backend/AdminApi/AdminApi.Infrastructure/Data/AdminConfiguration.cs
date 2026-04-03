using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AdminApi.Domain.Entities;

namespace AdminApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the Admin entity.
/// Configures the admin table mapping and column properties.
/// </summary>
public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    /// <summary>
    /// Configures the Admin entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder.</param>
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        // Table mapping
        builder.ToTable("admin");

        // Primary key
        builder.HasKey(a => a.Id);

        // Column configurations
        builder.Property(a => a.Id)
            .HasColumnName("id")
            .HasColumnType("int(11)")
            .IsRequired();

        builder.Property(a => a.Username)
            .HasColumnName("username")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(a => a.Password)
            .HasColumnName("password")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(a => a.CreationDate)
            .HasColumnName("creationDate")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()");

        builder.Property(a => a.UpdationDate)
            .HasColumnName("updationDate")
            .HasColumnType("timestamp")
            .ValueGeneratedOnUpdate();

        // Indexes
        builder.HasIndex(a => a.Username)
            .HasDatabaseName("IX_admin_username");
    }
}