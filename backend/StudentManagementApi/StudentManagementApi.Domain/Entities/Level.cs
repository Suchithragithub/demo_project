using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementApi.Domain.Entities
{
    [Table("level")]
    public class Level
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("level")]
        [MaxLength(255)]
        public string? LevelName { get; set; }

        [Column("creationDate")]
        public DateTime? CreationDate { get; set; }

        // Navigation properties
        public virtual ICollection<CourseEnroll> CourseEnrolls { get; set; } = new List<CourseEnroll>();
    }
}