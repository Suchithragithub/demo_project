namespace EnrollmentApi.Application.Models
{
    public class PrintableEnrollmentDto
    {
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public int CourseUnit { get; set; }
        public string Session { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public DateTime? EnrollDate { get; set; }
        public string Semester { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string StudentPhoto { get; set; } = string.Empty;
        public decimal StudentCgpa { get; set; }
        public string StudentRegno { get; set; } = string.Empty;
        public DateTime? StudentRegistrationDate { get; set; }
    }
}