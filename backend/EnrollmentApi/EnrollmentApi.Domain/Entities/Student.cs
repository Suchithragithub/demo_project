using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnrollmentApi.Domain.Entities
{
    [Table("students")]
    public class Student
    {
        [Key]
        [Column("studentRegno")]
        [StringLength(255)]
        public string StudentRegno { get; set; } = null!;

        // Navigation Properties
        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}