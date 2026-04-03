using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Domain.Entities;
using StudentManagementApi.Domain.Repositories;
using StudentManagementApi.Infrastructure.Data;

namespace StudentManagementApi.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Course?> GetByIdAsync(string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode))
            {
                return null;
            }

            return await _context.Set<Course>()
                .FirstOrDefaultAsync(c => c.CourseCode == courseCode);
        }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _context.Set<Course>()
                .OrderBy(c => c.CourseCode)
                .ToListAsync();
        }

        public async Task<Course> AddAsync(Course course)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            course.CreationDate = DateTime.UtcNow;

            await _context.Set<Course>().AddAsync(course);
            await _context.SaveChangesAsync();

            return course;
        }

        public async Task<Course> UpdateAsync(Course course)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            var existingCourse = await _context.Set<Course>()
                .FirstOrDefaultAsync(c => c.CourseCode == course.CourseCode);

            if (existingCourse == null)
            {
                throw new InvalidOperationException($"Course with code {course.CourseCode} not found.");
            }

            existingCourse.CourseName = course.CourseName;
            existingCourse.CourseUnit = course.CourseUnit;
            existingCourse.NoOfSeats = course.NoOfSeats;

            _context.Set<Course>().Update(existingCourse);
            await _context.SaveChangesAsync();

            return existingCourse;
        }

        public async Task<bool> DeleteAsync(string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode))
            {
                return false;
            }

            var course = await _context.Set<Course>()
                .FirstOrDefaultAsync(c => c.CourseCode == courseCode);

            if (course == null)
            {
                return false;
            }

            _context.Set<Course>().Remove(course);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}