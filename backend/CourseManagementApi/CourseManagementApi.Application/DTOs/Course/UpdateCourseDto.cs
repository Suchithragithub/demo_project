using System.ComponentModel.DataAnnotations;

namespace CourseManagementApi.Application.DTOs.Course;

/// <summary>
/// Data transfer object for updating an existing course
/// </summary>
public record UpdateCourseDto
{
    /// <summary>
    /// Unique identifier of the course to update
    /// </summary>
    [Required(ErrorMessage = "Course ID is required")]
    public int Id { get; init; }

    /// <summary>
    /// Unique course code identifier
    /// </summary>
    [Required(ErrorMessage = "Course code is required")]
    [MaxLength(50, ErrorMessage = "Course code cannot exceed 50 characters")]
    public string CourseCode { get; init; } = string.Empty;

    /// <summary>
    /// Full name of the course
    /// </summary>
    [Required(ErrorMessage = "Course name is required")]
    [MaxLength(255, ErrorMessage = "Course name cannot exceed 255 characters")]
    public string CourseName { get; init; } = string.Empty;

    /// <summary>
    /// Number of credit units for the course
    /// </summary>
    [Required(ErrorMessage = "Course unit is required")]
    [Range(1, 10, ErrorMessage = "Course unit must be between 1 and 10")]
    public int CourseUnit { get; init; }

    /// <summary>
    /// Maximum number of students that can enroll in this course
    /// </summary>
    [Required(ErrorMessage = "Total seats is required")]
    [Range(1, 1000, ErrorMessage = "Total seats must be between 1 and 1000")]
    public int TotalSeats { get; init; }
}