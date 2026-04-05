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
        public string StudentRegno { get; set; } = null!;

        [Column("name")]
        public string? Name { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("cgpa")]
        public decimal? Cgpa { get; set; }

        [Column("photo")]
        public string? Photo { get; set; }

        [Column("creationDate")]
        public DateTime? CreationDate { get; set; }

        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}