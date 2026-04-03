namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for student authentication response
/// </summary>
public record StudentAuthResponseDto
{
    /// <summary>
    /// Student's unique identifier
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Student's registration number
    /// </summary>
    public string RegNo { get; init; } = string.Empty;

    /// <summary>
    /// Student's full name
    /// </summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Student's email address
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Authentication token (JWT or session token)
    /// </summary>
    public string Token { get; init; } = string.Empty;

    /// <summary>
    /// Token expiration time
    /// </summary>
    public DateTime ExpiresAt { get; init; }
}