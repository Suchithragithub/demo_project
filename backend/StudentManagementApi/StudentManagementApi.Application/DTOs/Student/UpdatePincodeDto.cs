using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for updating student PIN code
/// </summary>
public record UpdatePincodeDto
{
    /// <summary>
    /// New PIN code to set
    /// </summary>
    [Required(ErrorMessage = "PIN code is required")]
    [MaxLength(20)]
    public string Pincode { get; init; } = string.Empty;
}