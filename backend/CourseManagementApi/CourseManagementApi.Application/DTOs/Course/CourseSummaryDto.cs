namespace CourseManagementApi.Application.DTOs.Course;

/// <summary>
/// Data transfer object containing summary information for course listings
/// </summary>
public record CourseSummaryDto
{
    /// <summary>
    /// Unique identifier of the course
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Unique course code identifier
    /// </summary>
    public string CourseCode { get; init; } = string.Empty;

    /// <summary>
    /// Full name of the course
    /// </summary>
    public string CourseName { get; init; } = string.Empty;

    /// <summary>
    /// Number of credit units for the course
    /// </summary>
    public int CourseUnit { get; init; }

    /// <summary>
    /// Maximum number of students that can enroll in this course
    /// </summary>
    public int TotalSeats { get; init; }

    /// <summary>
    /// Number of seats currently available for enrollment
    /// </summary>
    public int AvailableSeats { get; init; }
}