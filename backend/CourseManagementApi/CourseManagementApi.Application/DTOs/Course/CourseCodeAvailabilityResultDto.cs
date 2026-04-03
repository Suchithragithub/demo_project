namespace CourseManagementApi.Application.DTOs.Course;

/// <summary>
/// Data transfer object containing the result of a course code availability check
/// </summary>
public record CourseCodeAvailabilityResultDto
{
    /// <summary>
    /// The course code that was checked
    /// </summary>
    public string CourseCode { get; init; } = string.Empty;

    /// <summary>
    /// Indicates whether the course code is available for use
    /// </summary>
    public bool IsAvailable { get; init; }

    /// <summary>
    /// Optional message providing additional context about the availability status
    /// </summary>
    public string? Message { get; init; }
}