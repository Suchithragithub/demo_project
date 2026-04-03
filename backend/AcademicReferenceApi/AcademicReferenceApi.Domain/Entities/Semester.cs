using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademicReferenceApi.Domain.Entities
{
    [Table("semester")]
    public class Semester
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("semester")]
        public string? SemesterName { get; set; }

        [Column("creationDate")]
        public DateTime? CreationDate { get; set; }

        [Column("updationDate")]
        public string? UpdationDate { get; set; }

        // Navigation properties
        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}