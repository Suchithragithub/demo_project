namespace AdminApi.Application.DTOs.Admin;

/// <summary>
/// DTO for admin response data
/// </summary>
public record AdminResponseDto
{
    /// <summary>
    /// Admin unique identifier
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Admin username
    /// </summary>
    public string UserName { get; init; } = string.Empty;

    /// <summary>
    /// Admin full name
    /// </summary>
    public string? FullName { get; init; }

    /// <summary>
    /// Admin email address
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Date and time when admin was last updated
    /// </summary>
    public DateTime? UpdationDate { get; init; }
}