namespace AdminApi.Application.DTOs.News;

/// <summary>
/// DTO for news/announcement summary in list views
/// </summary>
public record NewsSummaryDto
{
    /// <summary>
    /// News unique identifier
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// News title/headline
    /// </summary>
    public string NewsTitle { get; init; } = string.Empty;

    /// <summary>
    /// Date and time when news was posted
    /// </summary>
    public DateTime PostingDate { get; init; }

    /// <summary>
    /// Date and time when news was last updated
    /// </summary>
    public DateTime? UpdationDate { get; init; }
}