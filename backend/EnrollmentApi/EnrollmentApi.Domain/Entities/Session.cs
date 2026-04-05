using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnrollmentApi.Domain.Entities
{
    [Table("session")]
    public class Session
    {
        [Key]
        public int Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}