using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnrollmentApi.Domain.Entities
{
    [Table("semester")]
    public class Semester
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        // Navigation Properties
        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}