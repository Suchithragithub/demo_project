namespace AcademicReferenceApi.Application.DTOs.Level
{
    /// <summary>
    /// DTO for creating a new Level.
    /// </summary>
    public class CreateLevelDto
    {
        public string LevelName { get; set; } = string.Empty;
    }
}