using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagementApi.Domain.Entities;

namespace StudentManagementApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the UserLog entity.
/// Configures the mapping between the UserLog entity and the userlog database table.
/// </summary>
public class UserLogConfiguration : IEntityTypeConfiguration<UserLog>
{
    /// <summary>
    /// Configures the UserLog entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder for UserLog.</param>
    public void Configure(EntityTypeBuilder<UserLog> builder)
    {
        // Table mapping
        builder.ToTable("userlog");

        // Primary key
        builder.HasKey(u => u.Id);

        // Id configuration
        builder.Property(u => u.Id)
            .HasColumnName("id")
            .HasColumnType("int(11)")
            .ValueGeneratedOnAdd()
            .IsRequired();

        // StudentRegno configuration
        builder.Property(u => u.StudentRegno)
            .HasColumnName("studentRegno")
            .HasMaxLength(255)
            .IsRequired(false);

        // UserIp configuration
        builder.Property(u => u.UserIp)
            .HasColumnName("userip")
            .HasColumnType("binary(16)")
            .IsRequired(false);

        // LoginTime configuration
        builder.Property(u => u.LoginTime)
            .HasColumnName("loginTime")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()");

        // Logout configuration
        builder.Property(u => u.Logout)
            .HasColumnName("logout")
            .HasMaxLength(255)
            .IsRequired(false);

        // Status configuration
        builder.Property(u => u.Status)
            .HasColumnName("status")
            .HasColumnType("int(11)")
            .IsRequired(false);

        // Indexes for performance
        builder.HasIndex(u => u.StudentRegno);
        builder.HasIndex(u => u.LoginTime);
    }
}