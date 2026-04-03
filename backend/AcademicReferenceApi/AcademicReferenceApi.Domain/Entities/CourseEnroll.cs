using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademicReferenceApi.Domain.Entities
{
    [Table("courseenrolls")]
    public class CourseEnroll
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("studentRegno")]
        public string? StudentRegno { get; set; }

        [Column("session")]
        public int? SessionId { get; set; }

        [Column("department")]
        public int? DepartmentId { get; set; }

        [Column("level")]
        public int? LevelId { get; set; }

        [Column("semester")]
        public int? SemesterId { get; set; }

        [Column("course")]
        public int? CourseId { get; set; }

        [Column("enrollDate")]
        public DateTime? EnrollDate { get; set; }

        // Navigation properties
        [ForeignKey("SessionId")]
        public virtual Session? Session { get; set; }

        [ForeignKey("DepartmentId")]
        public virtual Department? Department { get; set; }

        [ForeignKey("LevelId")]
        public virtual Level? Level { get; set; }

        [ForeignKey("SemesterId")]
        public virtual Semester? Semester { get; set; }
    }
}