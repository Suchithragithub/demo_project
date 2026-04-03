using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AcademicReferenceApi.Domain.Entities;

namespace AcademicReferenceApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the Session entity.
/// Configures the mapping between the Session entity and the session database table.
/// </summary>
public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    /// <summary>
    /// Configures the Session entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder for Session.</param>
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        // Table mapping
        builder.ToTable("session");

        // Primary key
        builder.HasKey(s => s.Id);

        // Column configurations
        builder.Property(s => s.Id)
            .HasColumnName("id")
            .HasColumnType("int(11)")
            .IsRequired();

        builder.Property(s => s.SessionName)
            .HasColumnName("session")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(s => s.CreationDate)
            .HasColumnName("creationDate")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()");

        // Index for session name for faster lookups
        builder.HasIndex(s => s.SessionName)
            .HasDatabaseName("IX_Session_SessionName");
    }
}