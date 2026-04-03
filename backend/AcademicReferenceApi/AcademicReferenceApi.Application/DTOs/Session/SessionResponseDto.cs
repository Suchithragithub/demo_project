namespace AcademicReferenceApi.Application.DTOs.Session
{
    /// <summary>
    /// Response DTO for Session entity.
    /// </summary>
    public class SessionResponseDto
    {
        public int Id { get; set; }
        public string SessionName { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
    }
}