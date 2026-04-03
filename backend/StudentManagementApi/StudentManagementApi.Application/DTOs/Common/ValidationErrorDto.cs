namespace StudentManagementApi.Application.DTOs.Common;

/// <summary>
/// DTO for validation error details
/// </summary>
public record ValidationErrorDto
{
    /// <summary>
    /// Field name that failed validation
    /// </summary>
    public string Field { get; init; } = string.Empty;

    /// <summary>
    /// Validation error message
    /// </summary>
    public string Message { get; init; } = string.Empty;
}