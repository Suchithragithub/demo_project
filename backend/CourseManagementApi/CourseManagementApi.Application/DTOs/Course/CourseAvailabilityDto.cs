namespace CourseManagementApi.Application.DTOs.Course;

/// <summary>
/// Data transfer object for checking course seat availability
/// </summary>
public record CourseAvailabilityDto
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
    /// Maximum number of students that can enroll in this course
    /// </summary>
    public int TotalSeats { get; init; }

    /// <summary>
    /// Number of students currently enrolled in the course
    /// </summary>
    public int EnrolledCount { get; init; }

    /// <summary>
    /// Number of seats currently available for enrollment
    /// </summary>
    public int AvailableSeats { get; init; }

    /// <summary>
    /// Indicates whether the course has available seats for enrollment
    /// </summary>
    public bool IsAvailable { get; init; }

    /// <summary>
    /// Percentage of seats that are currently filled
    /// </summary>
    public decimal OccupancyPercentage { get; init; }
}