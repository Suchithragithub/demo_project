namespace CourseManagementApi.Application.DTOs.Admin
{
    public class CreateCourseResponseDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public int? CourseId { get; set; }
    }
}