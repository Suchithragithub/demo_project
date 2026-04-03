using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for creating a new student registration
/// </summary>
public record CreateStudentDto
{
    /// <summary>
    /// Student's registration number (unique identifier)
    /// </summary>
    [Required(ErrorMessage = "Registration number is required")]
    [MaxLength(50)]
    public string RegNo { get; init; } = string.Empty;

    /// <summary>
    /// Student's first name
    /// </summary>
    [Required(ErrorMessage = "First name is required")]
    [MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    /// <summary>
    /// Student's middle name
    /// </summary>
    [MaxLength(100)]
    public string? MiddleName { get; init; }

    /// <summary>
    /// Student's last name
    /// </summary>
    [Required(ErrorMessage = "Last name is required")]
    [MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    /// <summary>
    /// Student's gender
    /// </summary>
    [Required(ErrorMessage = "Gender is required")]
    [MaxLength(10)]
    public string Gender { get; init; } = string.Empty;

    /// <summary>
    /// Student's contact number
    /// </summary>
    [Required(ErrorMessage = "Contact number is required")]
    [MaxLength(20)]
    public string ContactNo { get; init; } = string.Empty;

    /// <summary>
    /// Student's email address
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [MaxLength(100)]
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Student's password for authentication
    /// </summary>
    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    [MaxLength(255)]
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Student's photo (base64 encoded or file path)
    /// </summary>
    public string? Photo { get; init; }

    /// <summary>
    /// Student's current CGPA
    /// </summary>
    [Range(0.0, 5.0, ErrorMessage = "CGPA must be between 0.0 and 5.0")]
    public decimal? Cgpa { get; init; }

    /// <summary>
    /// Student's PIN code for verification
    /// </summary>
    [MaxLength(20)]
    public string? Pincode { get; init; }
}