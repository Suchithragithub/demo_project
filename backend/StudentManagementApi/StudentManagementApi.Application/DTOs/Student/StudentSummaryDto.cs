namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for student summary information in list views
/// </summary>
public record StudentSummaryDto
{
    /// <summary>
    /// Student's unique identifier
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Student's registration number
    /// </summary>
    public string RegNo { get; init; } = string.Empty;

    /// <summary>
    /// Student's full name
    /// </summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Student's email address
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Student's contact number
    /// </summary>
    public string ContactNo { get; init; } = string.Empty;

    /// <summary>
    /// Student's current CGPA
    /// </summary>
    public decimal? Cgpa { get; init; }

    /// <summary>
    /// Date when the student was registered
    /// </summary>
    public DateTime PostingDate { get; init; }
}