namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// Summary DTO for course enrollment.
/// Used for listing enrollments with essential information.
/// </summary>
public record CourseEnrollSummaryDto
{
    /// <summary>
    /// Unique enrollment identifier
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Student's registration number
    /// </summary>
    public string StudentRegno { get; init; } = string.Empty;

    /// <summary>
    /// Student's full name
    /// </summary>
    public string StudentName { get; init; } = string.Empty;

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
    /// Session name/year
    /// </summary>
    public string SessionName { get; init; } = string.Empty;

    /// <summary>
    /// Semester name
    /// </summary>
    public string SemesterName { get; init; } = string.Empty;

    /// <summary>
    /// Timestamp when the enrollment was created
    /// </summary>
    public DateTime PostingDate { get; init; }
}