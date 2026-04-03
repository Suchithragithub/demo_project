namespace AcademicReferenceApi.Application.DTOs.Session
{
    /// <summary>
    /// DTO for updating an existing Session.
    /// </summary>
    public class UpdateSessionDto
    {
        public int Id { get; set; }
        public string SessionName { get; set; } = string.Empty;
    }
}