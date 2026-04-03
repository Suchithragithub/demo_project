namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO representing the result of enrollment validation.
/// Indicates whether enrollment is allowed and provides reasons if not.
/// </summary>
public record EnrollmentValidationResultDto
{
    /// <summary>
    /// Indicates if the enrollment is valid and can proceed
    /// </summary>
    public bool IsValid { get; init; }

    /// <summary>
    /// Indicates if the student is already enrolled in this course
    /// </summary>
    public bool IsAlreadyEnrolled { get; init; }

    /// <summary>
    /// Indicates if the course has available seats
    /// </summary>
    public bool HasAvailableSeats { get; init; }

    /// <summary>
    /// Number of available seats remaining
    /// </summary>
    public int AvailableSeats { get; init; }

    /// <summary>
    /// List of validation error messages
    /// </summary>
    public List<string> ValidationErrors { get; init; } = new();

    /// <summary>
    /// Course information
    /// </summary>
    public CourseAvailabilityDto? CourseInfo { get; init; }
}