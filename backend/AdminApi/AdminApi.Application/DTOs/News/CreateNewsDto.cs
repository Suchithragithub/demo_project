using System.ComponentModel.DataAnnotations;

namespace AdminApi.Application.DTOs.News;

/// <summary>
/// DTO for creating a new news/announcement
/// </summary>
public record CreateNewsDto
{
    /// <summary>
    /// News title/headline
    /// </summary>
    [Required(ErrorMessage = "News title is required")]
    [MaxLength(255)]
    public string NewsTitle { get; init; } = string.Empty;

    /// <summary>
    /// News description/content
    /// </summary>
    [Required(ErrorMessage = "News description is required")]
    public string NewsDecription { get; init; } = string.Empty;
}