using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.UserLog;

/// <summary>
/// DTO for creating a new user log entry (login)
/// </summary>
public record CreateUserLogDto
{
    /// <summary>
    /// Student's registration number
    /// </summary>
    [Required(ErrorMessage = "Registration number is required")]
    [MaxLength(50)]
    public string StudentRegno { get; init; } = string.Empty;

    /// <summary>
    /// IP address from which the user is logging in
    /// </summary>
    [Required(ErrorMessage = "IP address is required")]
    [MaxLength(50)]
    public string UserIp { get; init; } = string.Empty;

    /// <summary>
    /// Login status code (e.g. 1 = success, 0 = failure)
    /// </summary>
    [Required]
    public int Status { get; init; }
}