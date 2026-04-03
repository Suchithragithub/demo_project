using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CourseManagementApi.Domain.Entities;
using CourseManagementApi.Domain.Repositories;
using CourseManagementApi.Infrastructure.Data;

namespace CourseManagementApi.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.CourseEnrolls)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _context.Courses
                .Include(c => c.CourseEnrolls)
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<Course> AddAsync(Course course)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            // Set creation date if not already set
            if (course.CreationDate == null)
            {
                course.CreationDate = DateTime.UtcNow;
            }

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            
            return course;
        }

        public async Task<Course> UpdateAsync(Course course)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            var existingCourse = await _context.Courses.FindAsync(course.Id);
            if (existingCourse == null)
            {
                throw new InvalidOperationException($"Course with ID {course.Id} not found.");
            }

            // Update properties
            existingCourse.CourseCode = course.CourseCode;
            existingCourse.CourseName = course.CourseName;
            existingCourse.CourseUnit = course.CourseUnit;
            existingCourse.NoofSeats = course.NoofSeats;
            existingCourse.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            _context.Courses.Update(existingCourse);
            await _context.SaveChangesAsync();
            
            return existingCourse;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return false;
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            
            return true;
        }
    }
}
