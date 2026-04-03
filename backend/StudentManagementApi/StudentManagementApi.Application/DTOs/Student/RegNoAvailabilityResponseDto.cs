namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for registration number availability check response
/// </summary>
public record RegNoAvailabilityResponseDto
{
    /// <summary>
    /// Registration number that was checked
    /// </summary>
    public string RegNo { get; init; } = string.Empty;

    /// <summary>
    /// Indicates if the registration number is available
    /// </summary>
    public bool IsAvailable { get; init; }

    /// <summary>
    /// Message describing the availability status
    /// </summary>
    public string Message { get; init; } = string.Empty;
}