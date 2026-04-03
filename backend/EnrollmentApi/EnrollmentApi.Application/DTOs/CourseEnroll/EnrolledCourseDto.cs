namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO representing a single enrolled course.
/// Used as part of enrollment reports and summaries.
/// </summary>
public record EnrolledCourseDto
{
    /// <summary>
    /// Enrollment ID
    /// </summary>
    public int EnrollmentId { get; init; }

    /// <summary>
    /// Course code
    /// </summary>
    public string CourseCode { get; init; } = string.Empty;

    /// <summary>
    /// Course name/title
    /// </summary>
    public string CourseName { get; init; } = string.Empty;

    /// <summary>
    /// Course credit units
    /// </summary>
    public int CourseUnit { get; init; }

    /// <summary>
    /// Date when the course was enrolled
    /// </summary>
    public DateTime EnrollmentDate { get; init; }
}