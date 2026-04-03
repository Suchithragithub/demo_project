using System.ComponentModel.DataAnnotations;

namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO for bulk course enrollment.
/// Allows a student to enroll in multiple courses at once.
/// </summary>
public record BulkEnrollmentDto
{
    /// <summary>
    /// Student's registration number
    /// </summary>
    [Required(ErrorMessage = "Student registration number is required")]
    [MaxLength(50)]
    public string StudentRegno { get; init; } = string.Empty;

    /// <summary>
    /// PIN code for verification
    /// </summary>
    [Required(ErrorMessage = "PIN code is required")]
    [MaxLength(20)]
    public string Pincode { get; init; } = string.Empty;

    /// <summary>
    /// Session ID for the enrollments
    /// </summary>
    [Required(ErrorMessage = "Session is required")]
    public int SessionId { get; init; }

    /// <summary>
    /// Department ID for the enrollments
    /// </summary>
    [Required(ErrorMessage = "Department is required")]
    public int DepartmentId { get; init; }

    /// <summary>
    /// Level ID for the enrollments
    /// </summary>
    [Required(ErrorMessage = "Level is required")]
    public int LevelId { get; init; }

    /// <summary>
    /// Semester ID for the enrollments
    /// </summary>
    [Required(ErrorMessage = "Semester is required")]
    public int SemesterId { get; init; }

    /// <summary>
    /// List of course IDs to enroll in
    /// </summary>
    [Required(ErrorMessage = "At least one course must be selected")]
    [MinLength(1, ErrorMessage = "At least one course must be selected")]
    public List<int> CourseIds { get; init; } = new();
}