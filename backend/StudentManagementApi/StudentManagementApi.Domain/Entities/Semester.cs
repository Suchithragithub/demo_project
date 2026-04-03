using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementApi.Domain.Entities
{
    [Table("semester")]
    public class Semester
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("semester")]
        [MaxLength(255)]
        public string? SemesterName { get; set; }

        [Column("creationDate")]
        public DateTime? CreationDate { get; set; }

        // Navigation properties
        public virtual ICollection<CourseEnroll> CourseEnrolls { get; set; } = new List<CourseEnroll>();
    }
}