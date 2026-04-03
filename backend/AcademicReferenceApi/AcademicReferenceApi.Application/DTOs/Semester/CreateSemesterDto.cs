namespace AcademicReferenceApi.Application.DTOs.Semester
{
    /// <summary>
    /// DTO for creating a new Semester.
    /// </summary>
    public class CreateSemesterDto
    {
        public string SemesterName { get; set; } = string.Empty;
    }
}