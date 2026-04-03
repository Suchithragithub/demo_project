using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for changing student password
/// </summary>
public record ChangePasswordDto
{
    /// <summary>
    /// Student's current password
    /// </summary>
    [Required(ErrorMessage = "Current password is required")]
    public string CurrentPassword { get; init; } = string.Empty;

    /// <summary>
    /// Student's new password
    /// </summary>
    [Required(ErrorMessage = "New password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    [MaxLength(255)]
    public string NewPassword { get; init; } = string.Empty;

    /// <summary>
    /// Confirmation of the new password
    /// </summary>
    [Required(ErrorMessage = "Password confirmation is required")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; init; } = string.Empty;
}