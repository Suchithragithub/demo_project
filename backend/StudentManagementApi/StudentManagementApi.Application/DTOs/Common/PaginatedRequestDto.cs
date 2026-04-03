using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.Common;

/// <summary>
/// DTO for paginated list requests
/// </summary>
public record PaginatedRequestDto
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
    /// Search term for filtering results
    /// </summary>
    [MaxLength(100)]
    public string? SearchTerm { get; init; }

    /// <summary>
    /// Field to sort by
    /// </summary>
    [MaxLength(50)]
    public string? SortBy { get; init; }

    /// <summary>
    /// Sort direction (asc/desc)
    /// </summary>
    [MaxLength(4)]
    public string SortDirection { get; init; } = "asc";
}