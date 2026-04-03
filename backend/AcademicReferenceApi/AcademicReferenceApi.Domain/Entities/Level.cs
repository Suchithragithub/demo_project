using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademicReferenceApi.Domain.Entities
{
    [Table("level")]
    public class Level
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("level")]
        public string? LevelName { get; set; }

        [Column("creationDate")]
        public DateTime? CreationDate { get; set; }

        // Navigation properties
        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}