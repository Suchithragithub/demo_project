namespace StudentManagementApi.Application.DTOs.UserLog;

/// <summary>
/// DTO for a full user log entry
/// </summary>
public record UserLogDto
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
    /// Logout timestamp (string as stored in DB)
    /// </summary>
    public string? Logout { get; init; }

    /// <summary>
    /// Session status code
    /// </summary>
    public int Status { get; init; }
}