namespace AdminApi.Application.DTOs.Admin
{
    public class ChangePasswordResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}