using System.ComponentModel.DataAnnotations;

namespace CourseManagementApi.Application.DTOs.Course;

/// <summary>
/// Data transfer object for searching courses with various filters
/// </summary>
public record SearchCoursesDto
{
    /// <summary>
    /// Search term to match against course code or course name
    /// </summary>
    [MaxLength(100, ErrorMessage = "Search term cannot exceed 100 characters")]
    public string? SearchTerm { get; init; }

    /// <summary>
    /// Filter by minimum number of course units
    /// </summary>
    [Range(1, 10, ErrorMessage = "Minimum course unit must be between 1 and 10")]
    public int? MinCourseUnit { get; init; }

    /// <summary>
    /// Filter by maximum number of course units
    /// </summary>
    [Range(1, 10, ErrorMessage = "Maximum course unit must be between 1 and 10")]
    public int? MaxCourseUnit { get; init; }

    /// <summary>
    /// Filter to show only courses with available seats
    /// </summary>
    public bool? OnlyAvailable { get; init; }

    /// <summary>
    /// Filter by minimum number of available seats
    /// </summary>
    [Range(0, 1000, ErrorMessage = "Minimum available seats must be between 0 and 1000")]
    public int? MinAvailableSeats { get; init; }

    /// <summary>
    /// Page number for pagination (1-based)
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0")]
    public int PageNumber { get; init; } = 1;

    /// <summary>
    /// Number of items per page
    /// </summary>
    [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
    public int PageSize { get; init; } = 10;

    /// <summary>
    /// Field name to sort by (CourseCode, CourseName, CourseUnit, TotalSeats, AvailableSeats)
    /// </summary>
    [MaxLength(50, ErrorMessage = "Sort by field cannot exceed 50 characters")]
    public string? SortBy { get; init; }

    /// <summary>
    /// Sort direction (true for ascending, false for descending)
    /// </summary>
    public bool SortAscending { get; init; } = true;
}