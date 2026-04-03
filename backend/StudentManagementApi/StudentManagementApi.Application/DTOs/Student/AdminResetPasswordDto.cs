using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for admin to reset student password
/// </summary>
public record AdminResetPasswordDto
{
    /// <summary>
    /// New password to set for the student
    /// </summary>
    [Required(ErrorMessage = "New password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    [MaxLength(255)]
    public string NewPassword { get; init; } = string.Empty;
}