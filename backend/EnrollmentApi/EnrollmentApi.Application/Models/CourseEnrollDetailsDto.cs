namespace EnrollmentApi.Application.Models
{
    public class CourseEnrollDetailsDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string Session { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public DateTime? EnrollDate { get; set; }
        public string? StudentName { get; set; }
        public string? StudentPhoto { get; set; }
        public decimal? Cgpa { get; set; }
        public DateTime? StudentRegDate { get; set; }
        public List<CourseEnrollCourseDto>? Courses { get; set; }
    }

    public class CourseEnrollCourseDto
    {
        public string? CourseName { get; set; }
        public string? CourseCode { get; set; }
        public int? CourseUnit { get; set; }
        public DateTime? EnrollDate { get; set; }
    }
}