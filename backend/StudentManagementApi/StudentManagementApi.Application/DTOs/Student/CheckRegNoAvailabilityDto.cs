using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for checking registration number availability
/// </summary>
public record CheckRegNoAvailabilityDto
{
    /// <summary>
    /// Registration number to check
    /// </summary>
    [Required(ErrorMessage = "Registration number is required")]
    [MaxLength(50)]
    public string RegNo { get; init; } = string.Empty;
}