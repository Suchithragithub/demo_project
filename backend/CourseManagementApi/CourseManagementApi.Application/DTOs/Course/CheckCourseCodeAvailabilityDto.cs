using System.ComponentModel.DataAnnotations;

namespace CourseManagementApi.Application.DTOs.Course;

/// <summary>
/// Data transfer object for checking if a course code is available (not already in use)
/// </summary>
public record CheckCourseCodeAvailabilityDto
{
    /// <summary>
    /// Course code to check for availability
    /// </summary>
    [Required(ErrorMessage = "Course code is required")]
    [MaxLength(50, ErrorMessage = "Course code cannot exceed 50 characters")]
    public string CourseCode { get; init; } = string.Empty;

    /// <summary>
    /// Optional course ID to exclude from the check (used when updating existing courses)
    /// </summary>
    public int? ExcludeCourseId { get; init; }
}