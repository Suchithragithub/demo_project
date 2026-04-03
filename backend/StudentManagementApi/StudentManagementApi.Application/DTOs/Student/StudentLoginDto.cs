using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for student login authentication
/// </summary>
public record StudentLoginDto
{
    /// <summary>
    /// Student's registration number
    /// </summary>
    [Required(ErrorMessage = "Registration number is required")]
    [MaxLength(50)]
    public string RegNo { get; init; } = string.Empty;

    /// <summary>
    /// Student's password
    /// </summary>
    [Required(ErrorMessage = "Password is required")]
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// IP address of the login request
    /// </summary>
    public string? IpAddress { get; init; }
}