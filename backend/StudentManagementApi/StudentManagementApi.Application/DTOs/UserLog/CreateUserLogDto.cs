using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.UserLog;

/// <summary>
/// DTO for creating a new user log entry (login)
/// </summary>
public record CreateUserLogDto
{
    /// <summary>
    /// User ID (student ID)
    /// </summary>
    [Required]
    public int UserId { get; init; }

    /// <summary>
    /// User's email address
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [MaxLength(100)]
    public string UserEmail { get; init; } = string.Empty;

    /// <summary>
    /// IP address from which the user is logging in
    /// </summary>
    [Required(ErrorMessage = "IP address is required")]
    [MaxLength(50)]
    public string UserIp { get; init; } = string.Empty;
}