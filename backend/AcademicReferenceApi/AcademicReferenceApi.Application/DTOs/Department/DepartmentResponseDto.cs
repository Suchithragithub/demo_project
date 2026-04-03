namespace AcademicReferenceApi.Application.DTOs.Department
{
    /// <summary>
    /// Response DTO for Department entity.
    /// </summary>
    public class DepartmentResponseDto
    {
        public int Id { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
    }
}