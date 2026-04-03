namespace AdminApi.Application.DTOs.Common;

/// <summary>
/// DTO for authentication response containing token and user information
/// </summary>
public record AuthenticationResponseDto
{
    /// <summary>
    /// JWT authentication token
    /// </summary>
    public string Token { get; init; } = string.Empty;

    /// <summary>
    /// Token expiration date and time
    /// </summary>
    public DateTime ExpiresAt { get; init; }

    /// <summary>
    /// Admin user identifier
    /// </summary>
    public int AdminId { get; init; }

    /// <summary>
    /// Admin username
    /// </summary>
    public string UserName { get; init; } = string.Empty;

    /// <summary>
    /// Admin full name
    /// </summary>
    public string? FullName { get; init; }
}