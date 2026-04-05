using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnrollmentApi.Domain.Entities
{
    [Table("course")]
    public class Course
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("courseName")]
        public string? CourseName { get; set; }

        [Column("courseCode")]
        public string? CourseCode { get; set; }

        [Column("courseUnit")]
        public int? CourseUnit { get; set; }

        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}