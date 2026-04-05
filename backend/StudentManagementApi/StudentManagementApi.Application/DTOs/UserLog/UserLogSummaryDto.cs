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
    public string StudentRegno { get; init; } = string.Empty;

    /// <summary>
    /// IP address from which the user logged in
    /// </summary>
    public string UserIp { get; init; } = string.Empty;

    /// <summary>
    /// Login timestamp
    /// </summary>
    public DateTime LoginTime { get; init; }

    /// <summary>
    /// Logout timestamp (null if session still active)
    /// </summary>
    public string? Logout { get; init; }

    /// <summary>
    /// Indicates if the session is currently active
    /// </summary>
    public bool IsActive => Logout == null;
}