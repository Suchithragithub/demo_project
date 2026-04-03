using System.ComponentModel.DataAnnotations;

namespace AdminApi.Application.DTOs.Admin;

/// <summary>
/// DTO for admin login request
/// </summary>
public record AdminLoginDto
{
    /// <summary>
    /// Admin username
    /// </summary>
    [Required(ErrorMessage = "Username is required")]
    [MaxLength(255)]
    public string UserName { get; init; } = string.Empty;

    /// <summary>
    /// Admin password
    /// </summary>
    [Required(ErrorMessage = "Password is required")]
    [MaxLength(255)]
    public string Password { get; init; } = string.Empty;
}