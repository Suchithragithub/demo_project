namespace AdminApi.Application.DTOs.Auth
{
    public class LogoutResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}