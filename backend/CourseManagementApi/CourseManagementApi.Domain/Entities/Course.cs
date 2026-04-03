using System;
using System.Collections.Generic;

namespace CourseManagementApi.Domain.Entities
{
    /// <summary>
    /// Represents a course in the course management system.
    /// </summary>
    public class Course
    {
        /// <summary>
        /// Gets or sets the unique identifier for the course.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the course code.
        /// </summary>
        public string? CourseCode { get; set; }

        /// <summary>
        /// Gets or sets the course name.
        /// </summary>
        public string? CourseName { get; set; }

        /// <summary>
        /// Gets or sets the course unit.
        /// </summary>
        public string? CourseUnit { get; set; }

        /// <summary>
        /// Gets or sets the number of seats available for the course.
        /// </summary>
        public int? NoOfSeats { get; set; }

        /// <summary>
        /// Gets or sets the number of seats available for the course.
        /// Alias for NoOfSeats to match database column naming.
        /// </summary>
        public int? NoofSeats
        {
            get => NoOfSeats;
            set => NoOfSeats = value;
        }

        /// <summary>
        /// Gets or sets the creation date of the course.
        /// </summary>
        public DateTime? CreationDate { get; set; }

        /// <summary>
        /// Gets or sets the last updation date of the course.
        /// </summary>
        public string? UpdationDate { get; set; }

        /// <summary>
        /// Gets or sets the collection of course enrollments.
        /// </summary>
        public virtual ICollection<CourseEnroll>? CourseEnrolls { get; set; }
    }
}