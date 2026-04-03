namespace EnrollmentApi.Application.DTOs.Common;

/// <summary>
/// Generic DTO for API responses.
/// Provides a consistent response structure across all endpoints.
/// </summary>
/// <typeparam name="T">The type of data being returned</typeparam>
public record ApiResponseDto<T>
{
    /// <summary>
    /// Indicates if the operation was successful
    /// </summary>
    public bool Success { get; init; }

    /// <summary>
    /// Response message
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// The response data
    /// </summary>
    public T? Data { get; init; }

    /// <summary>
    /// List of error messages if the operation failed
    /// </summary>
    public List<string>? Errors { get; init; }

    /// <summary>
    /// Timestamp when the response was generated
    /// </summary>
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}