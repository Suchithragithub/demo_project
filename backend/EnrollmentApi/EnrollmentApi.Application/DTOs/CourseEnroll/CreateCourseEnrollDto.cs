using System.ComponentModel.DataAnnotations;

namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO for creating a new course enrollment.
/// Used when a student enrolls in a course.
/// </summary>
public record CreateCourseEnrollDto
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
    /// Session ID for the enrollment
    /// </summary>
    [Required(ErrorMessage = "Session is required")]
    public int SessionId { get; init; }

    /// <summary>
    /// Department ID for the enrollment
    /// </summary>
    [Required(ErrorMessage = "Department is required")]
    public int DepartmentId { get; init; }

    /// <summary>
    /// Level ID for the enrollment
    /// </summary>
    [Required(ErrorMessage = "Level is required")]
    public int LevelId { get; init; }

    /// <summary>
    /// Semester ID for the enrollment
    /// </summary>
    [Required(ErrorMessage = "Semester is required")]
    public int SemesterId { get; init; }

    /// <summary>
    /// Course ID to enroll in
    /// </summary>
    [Required(ErrorMessage = "Course is required")]
    public int CourseId { get; init; }
}