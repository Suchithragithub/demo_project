namespace AdminApi.Application.DTOs.Auth
{
    public class AdminLoginResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? AdminId { get; set; }
        public string? Username { get; set; }
    }
}