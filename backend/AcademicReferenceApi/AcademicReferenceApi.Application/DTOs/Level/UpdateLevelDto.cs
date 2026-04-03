namespace AcademicReferenceApi.Application.DTOs.Level
{
    /// <summary>
    /// DTO for updating an existing Level.
    /// </summary>
    public class UpdateLevelDto
    {
        public int Id { get; set; }
        public string LevelName { get; set; } = string.Empty;
    }
}