using System;
using System.Collections.Generic;

namespace StudentManagementApi.Domain.Entities
{
    public class Student
    {
        public string StudentRegno { get; set; } = string.Empty;
        public string? StudentPhoto { get; set; }
        public string Password { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string? Pincode { get; set; }
        public int? Session { get; set; }
        public int? Department { get; set; }
        public int? Semester { get; set; }
        public decimal? Cgpa { get; set; }
        public DateTime? Creationdate { get; set; }
        public string? UpdationDate { get; set; }

        // Navigation properties
        public virtual ICollection<CourseEnroll> CourseEnrolls { get; set; } = new List<CourseEnroll>();
    }
}