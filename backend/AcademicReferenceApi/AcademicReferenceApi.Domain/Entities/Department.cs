using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademicReferenceApi.Domain.Entities
{
    [Table("department")]
    public class Department
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("department")]
        public string? DepartmentName { get; set; }

        [Column("creationDate")]
        public DateTime? CreationDate { get; set; }

        // Navigation properties
        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}