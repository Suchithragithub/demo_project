namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO for generating printable enrollment reports.
/// Contains comprehensive student and enrollment information for reporting.
/// </summary>
public record EnrollmentPrintDto
{
    /// <summary>
    /// Student's registration number
    /// </summary>
    public string StudentRegno { get; init; } = string.Empty;

    /// <summary>
    /// Student's full name
    /// </summary>
    public string StudentName { get; init; } = string.Empty;

    /// <summary>
    /// Student's email address
    /// </summary>
    public string? StudentEmail { get; init; }

    /// <summary>
    /// Student's CGPA
    /// </summary>
    public decimal? StudentCgpa { get; init; }

    /// <summary>
    /// Student's photo URL or path
    /// </summary>
    public string? StudentPhoto { get; init; }

    /// <summary>
    /// Session name/year
    /// </summary>
    public string SessionName { get; init; } = string.Empty;

    /// <summary>
    /// Department name
    /// </summary>
    public string DepartmentName { get; init; } = string.Empty;

    /// <summary>
    /// Department short name/code
    /// </summary>
    public string? DepartmentShortName { get; init; }

    /// <summary>
    /// Level name
    /// </summary>
    public string LevelName { get; init; } = string.Empty;

    /// <summary>
    /// Semester name
    /// </summary>
    public string SemesterName { get; init; } = string.Empty;

    /// <summary>
    /// List of enrolled courses for this student
    /// </summary>
    public List<EnrolledCourseDto> EnrolledCourses { get; init; } = new();

    /// <summary>
    /// Total credit units enrolled
    /// </summary>
    public int TotalUnits { get; init; }

    /// <summary>
    /// Date when the report was generated
    /// </summary>
    public DateTime GeneratedDate { get; init; }
}