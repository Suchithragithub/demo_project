namespace AcademicReferenceApi.Application.DTOs.Semester
{
    /// <summary>
    /// Response DTO for Semester entity.
    /// </summary>
    public class SemesterResponseDto
    {
        public int Id { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public string? UpdationDate { get; set; }
    }
}