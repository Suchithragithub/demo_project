using System.ComponentModel.DataAnnotations;

namespace AdminApi.Application.DTOs.Common;

/// <summary>
/// DTO for pagination request parameters
/// </summary>
public record PaginationRequestDto
{
    /// <summary>
    /// Page number (1-based)
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Page number must be at least 1")]
    public int PageNumber { get; init; } = 1;

    /// <summary>
    /// Number of items per page
    /// </summary>
    [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
    public int PageSize { get; init; } = 10;

    /// <summary>
    /// Optional search term for filtering
    /// </summary>
    [MaxLength(255)]
    public string? SearchTerm { get; init; }

    /// <summary>
    /// Optional field to sort by
    /// </summary>
    [MaxLength(50)]
    public string? SortBy { get; init; }

    /// <summary>
    /// Sort direction (asc or desc)
    /// </summary>
    [MaxLength(4)]
    public string SortDirection { get; init; } = "asc";
}