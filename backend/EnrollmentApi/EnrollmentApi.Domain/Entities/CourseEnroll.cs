using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnrollmentApi.Domain.Entities
{
    [Table("courseenrolls")]
    public class CourseEnroll
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("studentRegno")]
        [StringLength(255)]
        public string? StudentRegno { get; set; }

        [Column("pincode")]
        [StringLength(255)]
        public string? Pincode { get; set; }

        [Column("session")]
        public int? Session { get; set; }

        [Column("department")]
        public int? Department { get; set; }

        [Column("level")]
        public int? Level { get; set; }

        [Column("semester")]
        public int? Semester { get; set; }

        [Column("course")]
        public int? Course { get; set; }

        [Column("enrollDate")]
        public DateTime? EnrollDate { get; set; }

        // Navigation Properties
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