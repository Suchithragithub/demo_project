namespace EnrollmentApi.Application.Models
{
    public class EnrollmentHistoryDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string Session { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime? EnrollDate { get; set; }
        public string Semester { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string StudentRegno { get; set; } = string.Empty;
    }
}