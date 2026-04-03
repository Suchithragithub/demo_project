namespace StudentManagementApi.Application.DTOs.UserLog;

/// <summary>
/// DTO for user log summary in list views
/// </summary>
public record UserLogSummaryDto
{
    /// <summary>
    /// Log entry unique identifier
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Student's registration number
    /// </summary>
    public string RegNo { get; init; } = string.Empty;

    /// <summary>
    /// Student's full name
    /// </summary>
    public string StudentName { get; init; } = string.Empty;

    /// <summary>
    /// User's email address
    /// </summary>
    public string UserEmail { get; init; } = string.Empty;

    /// <summary>
    /// IP address from which the user logged in
    /// </summary>
    public string UserIp { get; init; } = string.Empty;

    /// <summary>
    /// Login timestamp
    /// </summary>
    public DateTime LoginTime { get; init; }

    /// <summary>
    /// Logout timestamp
    /// </summary>
    public DateTime? Logout { get; init; }

    /// <summary>
    /// Session duration in minutes (if logged out)
    /// </summary>
    public int? SessionDurationMinutes { get; init; }

    /// <summary>
    /// Indicates if the session is currently active
    /// </summary>
    public bool IsActive { get; init; }
}