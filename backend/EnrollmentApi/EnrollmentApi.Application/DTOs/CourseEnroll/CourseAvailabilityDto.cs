namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO for checking course seat availability.
/// Used to verify if a course has available seats before enrollment.
/// </summary>
public record CourseAvailabilityDto
{
    /// <summary>
    /// Course ID to check availability for
    /// </summary>
    public int CourseId { get; init; }

    /// <summary>
    /// Course code
    /// </summary>
    public string CourseCode { get; init; } = string.Empty;

    /// <summary>
    /// Course name/title
    /// </summary>
    public string CourseName { get; init; } = string.Empty;

    /// <summary>
    /// Total seats available for the course
    /// </summary>
    public int TotalSeats { get; init; }

    /// <summary>
    /// Number of seats currently enrolled
    /// </summary>
    public int EnrolledSeats { get; init; }

    /// <summary>
    /// Number of seats remaining
    /// </summary>
    public int AvailableSeats { get; init; }

    /// <summary>
    /// Indicates if the course has available seats
    /// </summary>
    public bool IsAvailable { get; init; }

    /// <summary>
    /// Indicates if the course is full
    /// </summary>
    public bool IsFull { get; init; }
}