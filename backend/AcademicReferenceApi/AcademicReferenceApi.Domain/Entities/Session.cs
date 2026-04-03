using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademicReferenceApi.Domain.Entities
{
    [Table("session")]
    public class Session
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("session")]
        public string? SessionName { get; set; }

        [Column("creationDate")]
        public DateTime? CreationDate { get; set; }

        // Navigation properties
        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}