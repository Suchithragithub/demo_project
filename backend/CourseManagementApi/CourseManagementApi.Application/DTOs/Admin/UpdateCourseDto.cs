namespace CourseManagementApi.Application.DTOs.Admin
{
    public class UpdateCourseDto
    {
        public string? CourseCode { get; set; }
        public string? CourseName { get; set; }
        public string? CourseUnit { get; set; }
        public int? NoofSeats { get; set; }
    }
}