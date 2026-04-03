using System.ComponentModel.DataAnnotations;

namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO for validating enrollment eligibility.
/// Used to check if a student can enroll in a course.
/// </summary>
public record ValidateEnrollmentDto
{
    /// <summary>
    /// Student's registration number
    /// </summary>
    [Required(ErrorMessage = "Student registration number is required")]
    [MaxLength(50)]
    public string StudentRegno { get; init; } = string.Empty;

    /// <summary>
    /// Course ID to validate enrollment for
    /// </summary>
    [Required(ErrorMessage = "Course ID is required")]
    public int CourseId { get; init; }

    /// <summary>
    /// Session ID for the enrollment
    /// </summary>
    [Required(ErrorMessage = "Session is required")]
    public int SessionId { get; init; }

    /// <summary>
    /// Semester ID for the enrollment
    /// </summary>
    [Required(ErrorMessage = "Semester is required")]
    public int SemesterId { get; init; }
}