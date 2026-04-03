namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO representing a failed enrollment attempt.
/// Contains information about why the enrollment failed.
/// </summary>
public record EnrollmentFailureDto
{
    /// <summary>
    /// Course ID that failed to enroll
    /// </summary>
    public int CourseId { get; init; }

    /// <summary>
    /// Course code
    /// </summary>
    public string CourseCode { get; init; } = string.Empty;

    /// <summary>
    /// Course name
    /// </summary>
    public string CourseName { get; init; } = string.Empty;

    /// <summary>
    /// Reason for enrollment failure
    /// </summary>
    public string FailureReason { get; init; } = string.Empty;

    /// <summary>
    /// List of specific error messages
    /// </summary>
    public List<string> ErrorMessages { get; init; } = new();
}