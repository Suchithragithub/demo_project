namespace AcademicReferenceApi.Application.DTOs.Session
{
    /// <summary>
    /// DTO for creating a new Session.
    /// </summary>
    public class CreateSessionDto
    {
        public string SessionName { get; set; } = string.Empty;
    }
}