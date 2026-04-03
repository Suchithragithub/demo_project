using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementApi.Domain.Entities
{
    [Table("course")]
    public class Course
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("courseCode")]
        [MaxLength(255)]
        public string? CourseCode { get; set; }

        [Column("courseName")]
        [MaxLength(255)]
        public string? CourseName { get; set; }

        [Column("courseUnit")]
        [MaxLength(255)]
        public string? CourseUnit { get; set; }

        [Column("noOfSeats")]
        public int? NoOfSeats { get; set; }

        [Column("creationDate")]
        public DateTime? CreationDate { get; set; }

        // Navigation properties
        public virtual ICollection<CourseEnroll> CourseEnrolls { get; set; } = new List<CourseEnroll>();
    }
}