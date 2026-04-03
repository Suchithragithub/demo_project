using System.ComponentModel.DataAnnotations;

namespace CourseManagementApi.Application.DTOs.Common;

/// <summary>
/// Data transfer object for pagination parameters
/// </summary>
public record PaginationRequestDto
{
    /// <summary>
    /// Page number to retrieve (1-based)
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0")]
    public int PageNumber { get; init; } = 1;

    /// <summary>
    /// Number of items per page
    /// </summary>
    [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
    public int PageSize { get; init; } = 10;

    /// <summary>
    /// Optional search term to filter results
    /// </summary>
    [MaxLength(100, ErrorMessage = "Search term cannot exceed 100 characters")]
    public string? SearchTerm { get; init; }

    /// <summary>
    /// Optional field name to sort by
    /// </summary>
    [MaxLength(50, ErrorMessage = "Sort by field cannot exceed 50 characters")]
    public string? SortBy { get; init; }

    /// <summary>
    /// Sort direction (true for ascending, false for descending)
    /// </summary>
    public bool SortAscending { get; init; } = true;
}