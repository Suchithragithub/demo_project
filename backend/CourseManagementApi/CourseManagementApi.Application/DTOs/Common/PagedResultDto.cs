namespace CourseManagementApi.Application.DTOs.Common;

/// <summary>
/// Generic data transfer object for paginated results
/// </summary>
/// <typeparam name="T">The type of items in the result set</typeparam>
public record PagedResultDto<T>
{
    /// <summary>
    /// Collection of items for the current page
    /// </summary>
    public IEnumerable<T> Items { get; init; } = Array.Empty<T>();

    /// <summary>
    /// Total number of items across all pages
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    /// Current page number (1-based)
    /// </summary>
    public int PageNumber { get; init; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; init; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public int TotalPages { get; init; }

    /// <summary>
    /// Indicates whether there is a previous page
    /// </summary>
    public bool HasPreviousPage { get; init; }

    /// <summary>
    /// Indicates whether there is a next page
    /// </summary>
    public bool HasNextPage { get; init; }
}