namespace EnrollmentApi.Application.DTOs.Common;

/// <summary>
/// Generic DTO for paginated results.
/// Used to return paginated lists of any entity type.
/// </summary>
/// <typeparam name="T">The type of items in the result</typeparam>
public record PagedResultDto<T>
{
    /// <summary>
    /// List of items for the current page
    /// </summary>
    public List<T> Items { get; init; } = new();

    /// <summary>
    /// Current page number (1-based)
    /// </summary>
    public int PageNumber { get; init; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; init; }

    /// <summary>
    /// Total number of items across all pages
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public int TotalPages { get; init; }

    /// <summary>
    /// Indicates if there is a previous page
    /// </summary>
    public bool HasPreviousPage { get; init; }

    /// <summary>
    /// Indicates if there is a next page
    /// </summary>
    public bool HasNextPage { get; init; }
}