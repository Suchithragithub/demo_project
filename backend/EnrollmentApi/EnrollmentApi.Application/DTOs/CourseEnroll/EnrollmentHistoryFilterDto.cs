namespace EnrollmentApi.Application.DTOs.CourseEnroll;

/// <summary>
/// DTO for filtering enrollment history queries.
/// Used for searching and filtering enrollment records.
/// </summary>
public record EnrollmentHistoryFilterDto
{
    /// <summary>
    /// Filter by student registration number
    /// </summary>
    public string? StudentRegno { get; init; }

    /// <summary>
    /// Filter by session ID
    /// </summary>
    public int? SessionId { get; init; }

    /// <summary>
    /// Filter by department ID
    /// </summary>
    public int? DepartmentId { get; init; }

    /// <summary>
    /// Filter by level ID
    /// </summary>
    public int? LevelId { get; init; }

    /// <summary>
    /// Filter by semester ID
    /// </summary>
    public int? SemesterId { get; init; }

    /// <summary>
    /// Filter by course ID
    /// </summary>
    public int? CourseId { get; init; }

    /// <summary>
    /// Filter by course code
    /// </summary>
    public string? CourseCode { get; init; }

    /// <summary>
    /// Filter enrollments from this date
    /// </summary>
    public DateTime? FromDate { get; init; }

    /// <summary>
    /// Filter enrollments to this date
    /// </summary>
    public DateTime? ToDate { get; init; }

    /// <summary>
    /// Page number for pagination (1-based)
    /// </summary>
    public int PageNumber { get; init; } = 1;

    /// <summary>
    /// Number of records per page
    /// </summary>
    public int PageSize { get; init; } = 20;
}