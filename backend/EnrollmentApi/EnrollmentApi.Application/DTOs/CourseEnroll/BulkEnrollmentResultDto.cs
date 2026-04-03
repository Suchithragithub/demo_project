namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO representing the result of a bulk enrollment operation.
/// Contains information about successful and failed enrollments.
/// </summary>
public record BulkEnrollmentResultDto
{
    /// <summary>
    /// Total number of courses attempted to enroll
    /// </summary>
    public int TotalAttempted { get; init; }

    /// <summary>
    /// Number of successful enrollments
    /// </summary>
    public int SuccessCount { get; init; }

    /// <summary>
    /// Number of failed enrollments
    /// </summary>
    public int FailureCount { get; init; }

    /// <summary>
    /// List of successfully enrolled courses
    /// </summary>
    public List<CourseEnrollSummaryDto> SuccessfulEnrollments { get; init; } = new();

    /// <summary>
    /// List of failed enrollment attempts with reasons
    /// </summary>
    public List<EnrollmentFailureDto> FailedEnrollments { get; init; } = new();

    /// <summary>
    /// Total credit units successfully enrolled
    /// </summary>
    public int TotalUnitsEnrolled { get; init; }
}