using System;

namespace CourseManagementApi.Domain.Entities
{
    /// <summary>
    /// Represents a course enrollment in the system.
    /// </summary>
    public class CourseEnroll
    {
        /// <summary>
        /// Gets or sets the unique identifier for the enrollment.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the student ID.
        /// </summary>
        public int? StudentId { get; set; }

        /// <summary>
        /// Gets or sets the course ID.
        /// </summary>
        public int? CourseId { get; set; }

        /// <summary>
        /// Gets or sets the enrollment date.
        /// </summary>
        public DateTime? EnrollDate { get; set; }

        /// <summary>
        /// Gets or sets the updation date.
        /// </summary>
        public string? UpdationDate { get; set; }

        /// <summary>
        /// Gets or sets the associated course.
        /// </summary>
        public virtual Course? Course { get; set; }
    }
}