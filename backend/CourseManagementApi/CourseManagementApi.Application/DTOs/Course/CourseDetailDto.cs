namespace CourseManagementApi.Application.DTOs.Course;

/// <summary>
/// Data transfer object containing complete course details
/// </summary>
public record CourseDetailDto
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

    /// <summary>
    /// Number of students currently enrolled in the course
    /// </summary>
    public int EnrolledCount { get; init; }

    /// <summary>
    /// Timestamp when the course was created
    /// </summary>
    public DateTime CreationDate { get; init; }

    /// <summary>
    /// Timestamp when the course was last updated
    /// </summary>
    public DateTime? UpdationDate { get; init; }
}