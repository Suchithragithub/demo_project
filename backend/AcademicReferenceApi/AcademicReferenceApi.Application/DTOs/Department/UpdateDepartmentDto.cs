namespace AcademicReferenceApi.Application.DTOs.Department
{
    /// <summary>
    /// DTO for updating an existing Department.
    /// </summary>
    public class UpdateDepartmentDto
    {
        public int Id { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }
}