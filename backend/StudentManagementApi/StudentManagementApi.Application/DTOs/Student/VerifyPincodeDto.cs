using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Application.DTOs.Student;

/// <summary>
/// DTO for verifying student PIN code
/// </summary>
public record VerifyPincodeDto
{
    /// <summary>
    /// PIN code to verify
    /// </summary>
    [Required(ErrorMessage = "PIN code is required")]
    [MaxLength(20)]
    public string Pincode { get; init; } = string.Empty;
}