namespace AcademicReferenceApi.Application.DTOs.Level
{
    /// <summary>
    /// Response DTO for Level entity.
    /// </summary>
    public class LevelResponseDto
    {
        public int Id { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
    }
}