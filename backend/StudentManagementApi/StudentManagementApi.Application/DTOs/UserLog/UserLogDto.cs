namespace StudentManagementApi.Application.DTOs.UserLog;

/// <summary>
/// DTO for user login/logout activity log
/// </summary>
public record UserLogDto
{
    /// <summary>
    /// Log entry unique identifier
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// User ID (student ID)
    /// </summary>
    public int UserId { get; init; }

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
    /// Current session status (active/inactive)
    /// </summary>
    public int Status { get; init; }
}