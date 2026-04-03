using System.ComponentModel.DataAnnotations;

namespace AdminApi.Application.DTOs.Admin;

/// <summary>
/// DTO for updating admin profile information
/// </summary>
public record UpdateAdminDto
{
    /// <summary>
    /// Admin username
    /// </summary>
    [Required(ErrorMessage = "Username is required")]
    [MaxLength(255)]
    public string UserName { get; init; } = string.Empty;

    /// <summary>
    /// Admin full name
    /// </summary>
    [MaxLength(255)]
    public string? FullName { get; init; }

    /// <summary>
    /// Admin email address
    /// </summary>
    [MaxLength(255)]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string? Email { get; init; }
}