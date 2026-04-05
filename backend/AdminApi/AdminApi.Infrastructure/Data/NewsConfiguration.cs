using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AdminApi.Domain.Entities;

namespace AdminApi.Infrastructure.Data;

/// <summary>
/// Entity type configuration for the News entity.
/// Configures the news table mapping and column properties.
/// </summary>
public class NewsConfiguration : IEntityTypeConfiguration<News>
{
    /// <summary>
    /// Configures the News entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder.</param>
    public void Configure(EntityTypeBuilder<News> builder)
    {
        // Table mapping
        builder.ToTable("news");

        // Primary key
        builder.HasKey(n => n.Id);

        // Column configurations
        builder.Property(n => n.Id)
            .HasColumnName("id")
            .HasColumnType("int(11)")
            .IsRequired();

        builder.Property(n => n.Newstitle)
            .HasColumnName("newstitle")
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");

        builder.Property(n => n.NewsDescription)
            .HasColumnName("newsDescription")
            .HasColumnType("mediumtext");

        builder.Property(n => n.PostingDate)
            .HasColumnName("postingDate")
            .HasColumnType("timestamp")
            .HasDefaultValueSql("current_timestamp()");

        // Indexes
        builder.HasIndex(n => n.PostingDate)
            .HasDatabaseName("IX_news_postingDate");
    }
}