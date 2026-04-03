using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementApi.Domain.Entities
{
    [Table("courseenrolls")]
    public class CourseEnroll
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("studentRegno")]
        [MaxLength(255)]
        public string? StudentRegno { get; set; }

        [Column("session")]
        [MaxLength(255)]
        public string? Session { get; set; }

        [Column("department")]
        [MaxLength(255)]
        public string? Department { get; set; }

        [Column("level")]
        [MaxLength(255)]
        public string? Level { get; set; }

        [Column("semester")]
        [MaxLength(255)]
        public string? Semester { get; set; }

        [Column("course")]
        [MaxLength(255)]
        public string? Course { get; set; }

        [Column("enrollDate")]
        public DateTime? EnrollDate { get; set; }

        // Navigation properties
        [ForeignKey("StudentRegno")]
        public virtual Student? Student { get; set; }

        [ForeignKey("Session")]
        public virtual Session? SessionNavigation { get; set; }

        [ForeignKey("Department")]
        public virtual Department? DepartmentNavigation { get; set; }

        [ForeignKey("Level")]
        public virtual Level? LevelNavigation { get; set; }

        [ForeignKey("Semester")]
        public virtual Semester? SemesterNavigation { get; set; }

        [ForeignKey("Course")]
        public virtual Course? CourseNavigation { get; set; }
    }
}