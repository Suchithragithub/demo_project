namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// Detailed DTO for course enrollment with complete academic context.
/// Used for displaying enrollment history with all related information.
/// </summary>
public record CourseEnrollDetailDto
{
    /// <summary>
    /// Unique enrollment identifier
    /// </summary>
    public int Id { get; init; }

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
    /// Session ID
    /// </summary>
    public int SessionId { get; init; }

    /// <summary>
    /// Session name/year
    /// </summary>
    public string SessionName { get; init; } = string.Empty;

    /// <summary>
    /// Department ID
    /// </summary>
    public int DepartmentId { get; init; }

    /// <summary>
    /// Department name
    /// </summary>
    public string DepartmentName { get; init; } = string.Empty;

    /// <summary>
    /// Department short name/code
    /// </summary>
    public string? DepartmentShortName { get; init; }

    /// <summary>
    /// Level ID
    /// </summary>
    public int LevelId { get; init; }

    /// <summary>
    /// Level name (e.g., "100 Level", "Year 1")
    /// </summary>
    public string LevelName { get; init; } = string.Empty;

    /// <summary>
    /// Semester ID
    /// </summary>
    public int SemesterId { get; init; }

    /// <summary>
    /// Semester name (e.g., "First Semester", "Fall")
    /// </summary>
    public string SemesterName { get; init; } = string.Empty;

    /// <summary>
    /// Course ID
    /// </summary>
    public int CourseId { get; init; }

    /// <summary>
    /// Course code
    /// </summary>
    public string CourseCode { get; init; } = string.Empty;

    /// <summary>
    /// Course name/title
    /// </summary>
    public string CourseName { get; init; } = string.Empty;

    /// <summary>
    /// Course credit units
    /// </summary>
    public int CourseUnit { get; init; }

    /// <summary>
    /// Total seats available for the course
    /// </summary>
    public int TotalSeats { get; init; }

    /// <summary>
    /// Timestamp when the enrollment was created
    /// </summary>
    public DateTime PostingDate { get; init; }

    /// <summary>
    /// Timestamp when the enrollment was last updated
    /// </summary>
    public DateTime? UpdationDate { get; init; }
}