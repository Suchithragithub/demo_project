namespace AcademicReferenceApi.Application.DTOs.Department
{
    /// <summary>
    /// DTO for creating a new Department.
    /// </summary>
    public class CreateDepartmentDto
    {
        public string DepartmentName { get; set; } = string.Empty;
    }
}