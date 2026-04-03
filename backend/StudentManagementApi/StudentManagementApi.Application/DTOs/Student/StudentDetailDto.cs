namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for detailed student information
/// </summary>
public record StudentDetailDto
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
    /// Student's first name
    /// </summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>
    /// Student's middle name
    /// </summary>
    public string? MiddleName { get; init; }

    /// <summary>
    /// Student's last name
    /// </summary>
    public string LastName { get; init; } = string.Empty;

    /// <summary>
    /// Student's full name (computed)
    /// </summary>
    public string FullName => string.IsNullOrWhiteSpace(MiddleName) 
        ? $"{FirstName} {LastName}" 
        : $"{FirstName} {MiddleName} {LastName}";

    /// <summary>
    /// Student's gender
    /// </summary>
    public string Gender { get; init; } = string.Empty;

    /// <summary>
    /// Student's contact number
    /// </summary>
    public string ContactNo { get; init; } = string.Empty;

    /// <summary>
    /// Student's email address
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Student's photo URL or base64 encoded string
    /// </summary>
    public string? Photo { get; init; }

    /// <summary>
    /// Student's current CGPA
    /// </summary>
    public decimal? Cgpa { get; init; }

    /// <summary>
    /// Indicates if student has a PIN code set
    /// </summary>
    public bool HasPincode { get; init; }

    /// <summary>
    /// Date and time when the student record was created
    /// </summary>
    public DateTime PostingDate { get; init; }

    /// <summary>
    /// Date and time when the student record was last updated
    /// </summary>
    public DateTime? UpdationDate { get; init; }
}