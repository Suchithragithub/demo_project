namespace AcademicReferenceApi.Application.DTOs.Semester
{
    /// <summary>
    /// DTO for updating an existing Semester.
    /// </summary>
    public class UpdateSemesterDto
    {
        public int Id { get; set; }
        public string SemesterName { get; set; } = string.Empty;
    }
}