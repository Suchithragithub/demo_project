namespace StudentManagementApi.Domain.Entities;

/// <summary>
/// Represents a user log entry for tracking student login activity.
/// Maps to the userlog table in the database.
/// </summary>
public class UserLog
{
    /// <summary>
    /// Gets or sets the unique identifier for the log entry (primary key).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the student registration number.
    /// </summary>
    public string? StudentRegno { get; set; }

    /// <summary>
    /// Gets or sets the user's IP address.
    /// </summary>
    public byte[]? UserIp { get; set; }

    /// <summary>
    /// Gets or sets the login timestamp.
    /// </summary>
    public DateTime? LoginTime { get; set; }

    /// <summary>
    /// Gets or sets the logout time.
    /// </summary>
    public string? Logout { get; set; }

    /// <summary>
    /// Gets or sets the status of the log entry.
    /// </summary>
    public int? Status { get; set; }
}